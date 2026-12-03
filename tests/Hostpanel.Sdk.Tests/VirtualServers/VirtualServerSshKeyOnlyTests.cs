using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Plugins.VirtualServers;
using Hostpanel.Sdk.Tests.Fakes;
using static Hostpanel.Sdk.Tests.Support.ContractViolationAsserts;

namespace Hostpanel.Sdk.Tests.VirtualServers;

/// <summary>Tests of the SSH-key-only outcome of a create and of the capability that requires a key.</summary>
public sealed class VirtualServerSshKeyOnlyTests
{
    /// <summary>The flag is an optional init member that is false by default, so existing plugins keep today's meaning.</summary>
    [Fact]
    public void SshKeyOnly_IsOptional_AndFalseByDefault()
    {
        var instance = new VirtualServerInstance("srv-1", null, null, null);

        instance.SshKeyOnly.Should().BeFalse();
        (instance with { SshKeyOnly = true }).SshKeyOnly.Should().BeTrue();
        typeof(VirtualServerInstance).GetConstructors().Should().ContainSingle().Which.GetParameters().Should().HaveCount(4);
        PluginCapabilities.VirtualServerSshKeyRequired.Should().Be("virtualServerSshKeyRequired");
    }

    /// <summary>A rebuild or a reset answers the same optional flag, false by default, with the one-parameter constructor kept.</summary>
    [Fact]
    public void RootPassword_SshKeyOnly_IsOptional_AndFalseByDefault()
    {
        var answer = new VirtualServerRootPassword(null);

        answer.SshKeyOnly.Should().BeFalse();
        (answer with { SshKeyOnly = true }).SshKeyOnly.Should().BeTrue();
        typeof(VirtualServerRootPassword).GetConstructors().Should().ContainSingle(c => c.GetParameters().Length == 1);
    }

    /// <summary>A create that reports SSH-key-only access passes and returns the instance.</summary>
    [Fact]
    public async Task AssertSshKeyOnly_Reported_Passes()
    {
        var created = new ScriptedVirtualServerPlugin { Create = _ => ValueResult<VirtualServerInstance, PanelRefusalReason>.Done(KeyOnly()) };
        var repeated = new ScriptedVirtualServerPlugin { Create = _ => ValueResult<VirtualServerInstance, PanelRefusalReason>.AlreadyDone(KeyOnly()) };

        (await VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(created, VirtualServerFixtures.Create)).SshKeyOnly.Should().BeTrue();
        (await VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(repeated, VirtualServerFixtures.Create)).SshKeyOnly.Should().BeTrue();
    }

    /// <summary>A create that hides the flag, answers a password or the lost flag next to it, or refuses, is rejected.</summary>
    [Fact]
    public async Task AssertSshKeyOnly_Broken_Throws()
    {
        var silent = new ScriptedVirtualServerPlugin { Create = _ => ValueResult<VirtualServerInstance, PanelRefusalReason>.Done(new VirtualServerInstance("srv-1", null, null, null)) };
        var password = new ScriptedVirtualServerPlugin { Create = _ => ValueResult<VirtualServerInstance, PanelRefusalReason>.Done(KeyOnly() with { GeneratedPassword = "x" }) };
        var lost = new ScriptedVirtualServerPlugin { Create = _ => ValueResult<VirtualServerInstance, PanelRefusalReason>.Done(KeyOnly() with { PasswordUnknown = true }) };
        var refused = new ScriptedVirtualServerPlugin { Create = _ => ValueResult<VirtualServerInstance, PanelRefusalReason>.Refused(PanelRefusalReason.Other) };

        await AssertViolationAsync(() => VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(silent, VirtualServerFixtures.Create), "did not set SshKeyOnly");
        await AssertViolationAsync(() => VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(password, VirtualServerFixtures.Create), "together with SshKeyOnly");
        await AssertViolationAsync(() => VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(lost, VirtualServerFixtures.Create), "together with SshKeyOnly");
        await AssertViolationAsync(() => VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(refused, VirtualServerFixtures.Create), "must answer Succeeded or AlreadyApplied");
    }

    /// <summary>A create without a key is a mistake of the test, not of the plugin.</summary>
    [Fact]
    public async Task AssertSshKeyOnly_WithoutKey_ThrowsArgument()
    {
        var plugin = new ScriptedVirtualServerPlugin();

        await FluentActions.Invoking(() => VirtualServerContract.AssertSshKeyOnlyIsReportedAsync(plugin, VirtualServerFixtures.Create with { SshPublicKey = null }))
            .Should().ThrowAsync<ArgumentException>();
    }

    private static VirtualServerInstance KeyOnly()
    {
        return new VirtualServerInstance("srv-1", "203.0.113.10", null, null) { SshKeyOnly = true };
    }
}
