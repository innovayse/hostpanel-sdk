using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Licences;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Tests.Fakes;
using static Hostpanel.Sdk.Tests.Support.ContractViolationAsserts;

namespace Hostpanel.Sdk.Tests.Licences;

/// <summary>Tests of <see cref="LicenceContract"/>: it accepts a well behaved plugin and rejects each way of breaking a promise.</summary>
public sealed class LicenceContractTests
{
    /// <summary>The binding every fixture uses.</summary>
    private static readonly LicenceBinding Binding = Bind("8.8.8.8");

    /// <summary>The issue every fixture sends.</summary>
    private static readonly LicenceIssueContext Issue = new(
        PanelFixtures.Server,
        new PanelService(42, null),
        new PanelClientRef("client-9", "client@example.test", "A Client"),
        "p1",
        Binding,
        "svc-42");

    /// <summary>An issue that finds its own licence on every repeat passes.</summary>
    [Fact]
    public async Task AssertIssue_RepeatFindsTheLicence_Passes()
    {
        var plugin = new ScriptedLicencePlugin();

        var first = await LicenceContract.AssertIssueIsIdempotentAsync(plugin, Issue, calls: 4);

        first.Value!.ProvisioningRef.Should().Be("lic-1");
        plugin.IssueCalls.Should().Be(4);
    }

    /// <summary>A plugin that buys the licence again on a repeat is rejected.</summary>
    [Fact]
    public async Task AssertIssue_BuysTwice_Throws()
    {
        var plugin = new ScriptedLicencePlugin { Issue = _ => ValueResult<LicenceDetails, PanelRefusalReason>.Done(Licence("lic-1", Binding)) };

        await AssertViolationAsync(() => LicenceContract.AssertIssueIsIdempotentAsync(plugin, Issue), "call 2");
    }

    /// <summary>A cancel that answers not found on a repeat is rejected.</summary>
    [Fact]
    public async Task AssertCancel_NotFoundOnRepeat_Throws()
    {
        var plugin = new ScriptedLicencePlugin { Cancel = ScriptedAnswers.PanelDoneThenNotFound };

        await AssertViolationAsync(() => LicenceContract.AssertCancelIsIdempotentAsync(plugin, PanelFixtures.Terminate));
    }

    /// <summary>A rebind that answers a licence bound elsewhere is rejected.</summary>
    [Fact]
    public async Task AssertRebind_WrongBinding_Throws()
    {
        var plugin = new ScriptedLicencePlugin();
        var context = new LicenceRebindContext(PanelFixtures.Server, PanelFixtures.Service, "p1", Bind("1.1.1.1"), "svc-42");

        await AssertViolationAsync(() => LicenceContract.AssertRebindIsIdempotentAsync(plugin, context), "another address");
    }

    /// <summary>A plugin that answers not found for a cancel of an unknown licence is rejected; a missing licence is already cancelled.</summary>
    [Fact]
    public async Task AssertUnknown_CancelNotFound_Throws()
    {
        var plugin = new ScriptedLicencePlugin { HoldsLicence = false, Cancel = _ => PanelActionResult.NotFound() };

        await AssertViolationAsync(() => LicenceContract.AssertUnknownLicenceIsNotFoundAsync(plugin, PanelFixtures.Account, "p1", Binding), nameof(ILicenceProviderPlugin.CancelLicenceAsync));
    }

    /// <summary>A well behaved plugin passes the unknown licence, read, products and connection checks.</summary>
    [Fact]
    public async Task WellBehavedPlugin_PassesReads()
    {
        var plugin = new ScriptedLicencePlugin();

        await LicenceContract.AssertUnknownLicenceIsNotFoundAsync(new ScriptedLicencePlugin { HoldsLicence = false }, PanelFixtures.Account, "p1", Binding);
        (await LicenceContract.AssertLicenceIsWellFormedAsync(plugin, PanelFixtures.Account)).Status.Should().Be(LicenceStatus.Active);
        (await LicenceContract.AssertProductsAreWellFormedAsync(plugin, new LicenceCatalogContext(PanelFixtures.Server))).Should().HaveCount(1);
        (await LicenceContract.AssertTestConnectionAnswersAsync(plugin, new PanelTestConnectionContext(PanelFixtures.Server))).Outcome.Should().Be(PanelConnectionOutcome.Connected);
    }

    /// <summary>A product listing with a repeated id is rejected.</summary>
    [Fact]
    public async Task AssertProducts_RepeatedId_Throws()
    {
        var product = new LicenceProduct("p1", "Product", [LicenceBindingKind.IpAddress]);
        var plugin = new ScriptedLicencePlugin { Products = [product, product] };

        await AssertViolationAsync(() => LicenceContract.AssertProductsAreWellFormedAsync(plugin, new LicenceCatalogContext(PanelFixtures.Server)), "twice");
    }

    /// <summary>Builds a binding from a known good address.</summary>
    /// <param name="text">The address.</param>
    /// <returns>The binding.</returns>
    private static LicenceBinding Bind(string text)
    {
        LicenceBinding.TryParse(text, out var binding).Should().BeTrue();
        return binding!;
    }

    /// <summary>Builds an active licence.</summary>
    /// <param name="reference">The vendor reference.</param>
    /// <param name="binding">The binding.</param>
    /// <returns>The licence.</returns>
    private static LicenceDetails Licence(string reference, LicenceBinding binding)
    {
        return new LicenceDetails(reference, "p1", binding, LicenceStatus.Active);
    }

    /// <summary>A licence plugin the tests script; by default a vendor that holds one active licence bound to the fixture address.</summary>
    private sealed class ScriptedLicencePlugin : ILicenceProviderPlugin
    {
        /// <summary>Gets or sets a value telling whether the vendor holds the licence of the call.</summary>
        public bool HoldsLicence { get; set; } = true;

        /// <summary>Gets or sets what an issue answers per call; <see langword="null"/> keeps the default.</summary>
        public Func<int, ValueResult<LicenceDetails, PanelRefusalReason>>? Issue { get; set; }

        /// <summary>Gets or sets what a cancel answers per call; <see langword="null"/> keeps the default.</summary>
        public Func<int, PanelActionResult>? Cancel { get; set; }

        /// <summary>Gets or sets the products the listing answers.</summary>
        public IReadOnlyList<LicenceProduct> Products { get; set; } = [new LicenceProduct("p1", "Product", [LicenceBindingKind.IpAddress])];

        /// <summary>Gets how often the issue was called.</summary>
        public int IssueCalls { get; private set; }

        /// <summary>Gets how often the cancel was called.</summary>
        private int CancelCalls { get; set; }

        /// <inheritdoc/>
        public Task<ValueResult<IReadOnlyList<LicenceProduct>, PanelRefusalReason>> ListLicenceProductsAsync(LicenceCatalogContext context, CancellationToken ct)
        {
            return Task.FromResult(ValueResult<IReadOnlyList<LicenceProduct>, PanelRefusalReason>.Done(Products));
        }

        /// <inheritdoc/>
        public Task<ValueResult<LicenceDetails, PanelRefusalReason>> IssueLicenceAsync(LicenceIssueContext context, CancellationToken ct)
        {
            IssueCalls++;
            if (Issue is not null)
            {
                return Task.FromResult(Issue(IssueCalls));
            }

            var licence = Licence("lic-1", context.Binding);
            return Task.FromResult(IssueCalls == 1
                ? ValueResult<LicenceDetails, PanelRefusalReason>.Done(licence)
                : ValueResult<LicenceDetails, PanelRefusalReason>.AlreadyDone(licence));
        }

        /// <inheritdoc/>
        public Task<ValueResult<LicenceDetails, PanelRefusalReason>> GetLicenceAsync(PanelAccountContext context, CancellationToken ct)
        {
            return Task.FromResult(HoldsLicence
                ? ValueResult<LicenceDetails, PanelRefusalReason>.Done(Licence("lic-1", Binding))
                : ValueResult<LicenceDetails, PanelRefusalReason>.NotFound());
        }

        /// <inheritdoc/>
        public Task<ValueResult<LicenceDetails, PanelRefusalReason>> RebindLicenceAsync(LicenceRebindContext context, CancellationToken ct)
        {
            return Task.FromResult(HoldsLicence
                ? ValueResult<LicenceDetails, PanelRefusalReason>.AlreadyDone(Licence("lic-1", Binding))
                : ValueResult<LicenceDetails, PanelRefusalReason>.NotFound());
        }

        /// <inheritdoc/>
        public Task<PanelActionResult> SuspendLicenceAsync(PanelSuspendContext context, CancellationToken ct)
        {
            return Task.FromResult(HoldsLicence ? PanelActionResult.AlreadyDone() : PanelActionResult.NotFound());
        }

        /// <inheritdoc/>
        public Task<PanelActionResult> UnsuspendLicenceAsync(PanelAccountContext context, CancellationToken ct)
        {
            return Task.FromResult(HoldsLicence ? PanelActionResult.AlreadyDone() : PanelActionResult.NotFound());
        }

        /// <inheritdoc/>
        public Task<PanelActionResult> CancelLicenceAsync(PanelTerminateContext context, CancellationToken ct)
        {
            CancelCalls++;
            if (Cancel is not null)
            {
                return Task.FromResult(Cancel(CancelCalls));
            }

            return Task.FromResult(HoldsLicence && CancelCalls == 1 ? PanelActionResult.Done() : PanelActionResult.AlreadyDone());
        }

        /// <inheritdoc/>
        public Task<PanelConnectionTestResult> TestLicenceConnectionAsync(PanelTestConnectionContext context, CancellationToken ct)
        {
            return Task.FromResult(PanelConnectionTestResult.Connected(null, 1));
        }
    }
}
