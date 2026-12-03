using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Plugins.VirtualServers;
using Hostpanel.Sdk.Tests.Fakes;
using static Hostpanel.Sdk.Tests.Support.ContractViolationAsserts;

namespace Hostpanel.Sdk.Tests.VirtualServers;

/// <summary>Tests of the plan display name, the hard power off and the scheduled terminate.</summary>
public sealed class VirtualServerPowerAndTerminateTests
{
    private static readonly DateTimeOffset RemovalAt = new(2027, 1, 31, 0, 0, 0, TimeSpan.Zero);

    /// <summary>The new members are optional and the capability names are fixed.</summary>
    [Fact]
    public void NewMembers_AreOptional_AndCapabilitiesAreFixed()
    {
        var plan = new VirtualServerPlan("42", 2, null, null);

        plan.DisplayName.Should().BeNull();
        (plan with { DisplayName = "Small" }).DisplayName.Should().Be("Small");
        typeof(VirtualServerPlan).GetConstructors().Should().ContainSingle().Which.GetParameters().Should().HaveCount(4);
        PluginCapabilities.VirtualServerPowerOff.Should().Be("virtualServerPowerOff");
        PluginCapabilities.VirtualServerScheduledTerminate.Should().Be("virtualServerScheduledTerminate");
        typeof(IVirtualServerPowerOffPlugin).GetInterfaces().Should().Contain(typeof(IVirtualServerPlugin));
        typeof(IVirtualServerScheduledTerminatePlugin).GetInterfaces().Should().Contain(typeof(IVirtualServerPlugin));
        VirtualServerTermination.Removed.RemovalScheduledAt.Should().BeNull();
    }

    /// <summary>A power off that answers success then already applied passes; one that answers not found is rejected.</summary>
    [Fact]
    public async Task AssertPowerOff_Idempotent_PassesAndBrokenThrows()
    {
        var good = new ScriptedVirtualServerPlugin();
        var broken = new ScriptedVirtualServerPlugin { PowerOff = call => call == 1 ? PanelActionResult.Done() : PanelActionResult.NotFound() };

        (await VirtualServerContract.AssertPowerOffIsIdempotentAsync(good, PanelFixtures.Account)).Outcome.Should().Be(PanelOperationOutcome.Succeeded);
        await FluentActions.Invoking(() => VirtualServerContract.AssertPowerOffIsIdempotentAsync(broken, PanelFixtures.Account))
            .Should().ThrowAsync<Hostpanel.Sdk.Plugins.StoredCredentials.PluginContractViolationException>();
    }

    /// <summary>A scheduled terminate that repeats the same date as already applied passes and returns the first answer.</summary>
    [Fact]
    public async Task AssertScheduledTerminate_SameDate_Passes()
    {
        var plugin = new ScriptedVirtualServerPlugin
        {
            ScheduledTerminate = call => call == 1 ? Done(RemovalAt) : AlreadyDone(RemovalAt),
        };

        var termination = await VirtualServerContract.AssertScheduledTerminateIsIdempotentAsync(plugin, PanelFixtures.Terminate);

        termination.RemovalScheduledAt.Should().Be(RemovalAt);
    }

    /// <summary>A repeat answered as a fresh success, a moving date or a refusal is rejected.</summary>
    [Fact]
    public async Task AssertScheduledTerminate_Broken_Throws()
    {
        var twice = new ScriptedVirtualServerPlugin { ScheduledTerminate = _ => Done(RemovalAt) };
        var moving = new ScriptedVirtualServerPlugin { ScheduledTerminate = call => call == 1 ? Done(RemovalAt) : AlreadyDone(RemovalAt.AddDays(call)) };
        var refused = new ScriptedVirtualServerPlugin { ScheduledTerminate = _ => ValueResult<VirtualServerTermination, PanelRefusalReason>.Refused(PanelRefusalReason.Other) };

        await AssertViolationAsync(() => VirtualServerContract.AssertScheduledTerminateIsIdempotentAsync(twice, PanelFixtures.Terminate), "must answer AlreadyApplied");
        await AssertViolationAsync(() => VirtualServerContract.AssertScheduledTerminateIsIdempotentAsync(moving, PanelFixtures.Terminate), "another removal date");
        await AssertViolationAsync(() => VirtualServerContract.AssertScheduledTerminateIsIdempotentAsync(refused, PanelFixtures.Terminate), "must answer Succeeded or AlreadyApplied");
    }

    private static ValueResult<VirtualServerTermination, PanelRefusalReason> Done(DateTimeOffset at)
    {
        return ValueResult<VirtualServerTermination, PanelRefusalReason>.Done(new VirtualServerTermination(at));
    }

    private static ValueResult<VirtualServerTermination, PanelRefusalReason> AlreadyDone(DateTimeOffset at)
    {
        return ValueResult<VirtualServerTermination, PanelRefusalReason>.AlreadyDone(new VirtualServerTermination(at));
    }
}
