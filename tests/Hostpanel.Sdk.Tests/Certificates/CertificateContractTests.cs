using Hostpanel.Sdk.Plugins.Certificates;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Tests.Fakes;
using static Hostpanel.Sdk.Tests.Support.ContractViolationAsserts;

namespace Hostpanel.Sdk.Tests.Certificates;

/// <summary>Tests of <see cref="CertificateContract"/>: it accepts a well behaved plugin and rejects each way of breaking a promise.</summary>
public sealed class CertificateContractTests
{
    /// <summary>An order that finds itself on every repeat passes.</summary>
    [Fact]
    public async Task AssertOrder_RepeatFindsTheOrder_Passes()
    {
        var plugin = new ScriptedCertificatePlugin();

        var first = await CertificateContract.AssertOrderIsIdempotentAsync(plugin, CertificateFixtures.Order, calls: 4);

        first.Outcome.Should().Be(PanelOperationOutcome.Succeeded);
        first.Value!.ProvisioningRef.Should().Be("ord-1");
        plugin.CallsOf(nameof(IProvisioningCertificatePlugin.OrderAsync)).Should().Be(4);
    }

    /// <summary>A plugin that buys again on a repeat is rejected.</summary>
    [Fact]
    public async Task AssertOrder_BuysTwice_Throws()
    {
        var plugin = new ScriptedCertificatePlugin
        {
            Order = _ => ValueResult<CertificateOrderState, PanelRefusalReason>.Done(ScriptedCertificatePlugin.DefaultOrder),
        };

        await AssertViolationAsync(() => CertificateContract.AssertOrderIsIdempotentAsync(plugin, CertificateFixtures.Order), "call 2");
    }

    /// <summary>A plugin that answers another order on a repeat is rejected.</summary>
    [Fact]
    public async Task AssertOrder_ReferenceChanges_Throws()
    {
        var plugin = new ScriptedCertificatePlugin
        {
            Order = call => call == 1
                ? ValueResult<CertificateOrderState, PanelRefusalReason>.Done(ScriptedCertificatePlugin.DefaultOrder)
                : ValueResult<CertificateOrderState, PanelRefusalReason>.AlreadyDone(ScriptedCertificatePlugin.DefaultOrder with { ProvisioningRef = "ord-9" }),
        };

        await AssertViolationAsync(() => CertificateContract.AssertOrderIsIdempotentAsync(plugin, CertificateFixtures.Order), "reference");
    }

    /// <summary>A renewal keyed by the new service reference passes.</summary>
    [Fact]
    public async Task AssertRenew_Idempotent_Passes()
    {
        var plugin = new ScriptedCertificatePlugin();

        var first = await CertificateContract.AssertRenewIsIdempotentAsync(plugin, new CertificateRenewContext(CertificateFixtures.Order, "ord-1"));

        first.Value!.ProvisioningRef.Should().Be("ord-2");
    }

    /// <summary>The order is found again under its service reference.</summary>
    [Fact]
    public async Task AssertFound_SameOrder_Passes()
    {
        var plugin = new ScriptedCertificatePlugin();

        await CertificateContract.AssertOrderIsFoundByServiceReferenceAsync(plugin, CertificateFixtures.Order);

        plugin.CallsOf(nameof(IProvisioningCertificatePlugin.FindOrderAsync)).Should().Be(1);
    }

    /// <summary>A find that does not see the order it placed is rejected, so a retry would buy twice.</summary>
    [Fact]
    public async Task AssertFound_FindMisses_Throws()
    {
        var plugin = new ScriptedCertificatePlugin
        {
            Find = _ => ValueResult<CertificateOrderState, PanelRefusalReason>.NotFound(),
        };

        await AssertViolationAsync(() => CertificateContract.AssertOrderIsFoundByServiceReferenceAsync(plugin, CertificateFixtures.Order), "NotFound");
    }

    /// <summary>An authority that holds nothing answers not found everywhere.</summary>
    [Fact]
    public async Task AssertUnknown_NotFound_Passes()
    {
        var plugin = new ScriptedCertificatePlugin { HoldsOrder = false };

        await CertificateContract.AssertUnknownOrderIsNotFoundAsync(plugin, PanelFixtures.Server, "svc-unknown", new PanelService(7, "ord-unknown"));
    }

    /// <summary>Cancel and revoke that are applied once and then already applied pass.</summary>
    [Fact]
    public async Task AssertCancelAndRevoke_Idempotent_Pass()
    {
        var plugin = new ScriptedCertificatePlugin();

        await CertificateContract.AssertCancelIsIdempotentAsync(plugin, CertificateFixtures.Action);
        await CertificateContract.AssertRevokeIsIdempotentAsync(plugin, CertificateFixtures.Action);
    }

    /// <summary>A plugin that does not declare revoke passes when it answers not supported, and one that declares it must revoke.</summary>
    [Fact]
    public async Task AssertRevokeMatchesCapability_FollowsTheDeclaration()
    {
        await CertificateContract.AssertRevokeMatchesCapabilityAsync(new ScriptedCertificatePlugin { SupportsRevoke = false }, CertificateFixtures.Action, revokeDeclared: false);
        await CertificateContract.AssertRevokeMatchesCapabilityAsync(new ScriptedCertificatePlugin(), CertificateFixtures.Action, revokeDeclared: true);
        await AssertViolationAsync(() => CertificateContract.AssertRevokeMatchesCapabilityAsync(new ScriptedCertificatePlugin(), CertificateFixtures.Action, revokeDeclared: false), "NotSupported");
    }

    /// <summary>A per name approver wins over the order's approver, which covers every other name.</summary>
    [Fact]
    public void ApproverEmailFor_PrefersTheNamesOwnApprover()
    {
        var dcv = new CertificateDcvChoice(CertificateDcvMethod.Email, "admin@example.test")
        {
            ApproverEmails = new Dictionary<string, string> { ["www.example.test"] = "webmaster@www.example.test" },
        };

        dcv.ApproverEmailFor("www.example.test").Should().Be("webmaster@www.example.test");
        dcv.ApproverEmailFor("example.test").Should().Be("admin@example.test");
        dcv.ToString().Should().NotContain("webmaster@");
    }

    /// <summary>A name in another letter case still finds its own approver, as DNS names compare without case.</summary>
    [Fact]
    public void ApproverEmailFor_IgnoresLetterCase()
    {
        var dcv = new CertificateDcvChoice(CertificateDcvMethod.Email, "admin@example.test")
        {
            ApproverEmails = new Dictionary<string, string> { ["www.example.test"] = "webmaster@www.example.test" },
        };

        dcv.ApproverEmailFor("WWW.Example.Test").Should().Be("webmaster@www.example.test");
    }

    /// <summary>The appended values and the capability keep their wire values.</summary>
    [Fact]
    public void AppendedValues_AreStable()
    {
        ((int)CertificateDcvMethod.DnsTxt).Should().Be(4);
        PluginCapabilities.CertificateRevoke.Should().Be("certificateRevoke");
    }

    /// <summary>A cancel that answers not found on a repeat is rejected.</summary>
    [Fact]
    public async Task AssertCancel_NotFoundOnRepeat_Throws()
    {
        var plugin = new ScriptedCertificatePlugin
        {
            Cancel = call => call == 1 ? PanelActionResult.Done() : PanelActionResult.NotFound(),
        };

        await AssertViolationAsync(() => CertificateContract.AssertCancelIsIdempotentAsync(plugin, CertificateFixtures.Action), "NotFound");
    }

    /// <summary>A well formed catalogue passes.</summary>
    [Fact]
    public async Task AssertCatalog_WellFormed_Passes()
    {
        var products = await CertificateContract.AssertCatalogIsWellFormedAsync(new ScriptedCertificatePlugin(), new CertificateCatalogContext(PanelFixtures.Server));

        products.Should().ContainSingle();
    }

    /// <summary>Each broken catalogue rule is rejected.</summary>
    /// <param name="broken">Which rule the product breaks.</param>
    /// <param name="expected">A part of the message.</param>
    [Theory]
    [InlineData("duplicate", "twice")]
    [InlineData("noTerms", "terms")]
    [InlineData("costOnly", "Currency")]
    [InlineData("badCurrency", "three upper case")]
    [InlineData("negativeSans", "MaxSans")]
    public async Task AssertCatalog_Broken_Throws(string broken, string expected)
    {
        var product = CertificateFixtures.Product;
        IReadOnlyList<CertificateProduct> products = broken switch
        {
            "duplicate" => [product, product],
            "noTerms" => [product with { TermsMonths = [] }],
            "costOnly" => [product with { Cost = 5m }],
            "badCurrency" => [product with { Cost = 5m, Currency = "usd" }],
            _ => [product with { MaxSans = -1 }],
        };
        var plugin = new ScriptedCertificatePlugin
        {
            Products = _ => ValueResult<IReadOnlyList<CertificateProduct>, PanelRefusalReason>.Done(products),
        };

        await AssertViolationAsync(() => CertificateContract.AssertCatalogIsWellFormedAsync(plugin, new CertificateCatalogContext(PanelFixtures.Server)), expected);
    }

    /// <summary>A DnsTxt step with its record name and value passes, and the values reach the caller.</summary>
    [Fact]
    public async Task AssertValidationSteps_TxtWithNameAndValue_Passes()
    {
        var step = new CertificateValidationStep("example.com", CertificateDcvMethod.DnsTxt, CertificateValidationStepStatus.Pending)
        {
            TxtRecordName = "_dnsauth.example.com",
            TxtRecordValue = "token-123",
        };
        var plugin = new ScriptedCertificatePlugin
        {
            Status = _ => ValueResult<CertificateOrderState, PanelRefusalReason>.Done(new CertificateOrderState("ord-1", CertificateStatus.Validating, [step])),
        };

        var state = await CertificateContract.AssertValidationStepsAreWellFormedAsync(plugin, PanelFixtures.Account);

        state.ValidationSteps.Should().ContainSingle().Which.TxtRecordName.Should().Be("_dnsauth.example.com");
    }

    /// <summary>A DnsTxt step without its record, a TXT record on another method, or half a CNAME is rejected.</summary>
    /// <param name="broken">Which rule the step breaks.</param>
    /// <param name="expected">A part of the message.</param>
    [Theory]
    [InlineData("noValue", "TxtRecordValue")]
    [InlineData("noName", "TxtRecordName")]
    [InlineData("txtOnHttp", "another method")]
    [InlineData("halfCname", "CnameTarget")]
    public async Task AssertValidationSteps_Broken_Throws(string broken, string expected)
    {
        var txt = new CertificateValidationStep("example.com", CertificateDcvMethod.DnsTxt, CertificateValidationStepStatus.Pending);
        var step = broken switch
        {
            "noValue" => txt with { TxtRecordName = "_dnsauth.example.com" },
            "noName" => txt with { TxtRecordValue = "token-123" },
            "txtOnHttp" => txt with { Method = CertificateDcvMethod.Http, TxtRecordName = "_dnsauth.example.com", TxtRecordValue = "token-123" },
            _ => txt with { Method = CertificateDcvMethod.Cname, CnameHost = "_abc.example.com" },
        };
        var plugin = new ScriptedCertificatePlugin
        {
            Status = _ => ValueResult<CertificateOrderState, PanelRefusalReason>.Done(new CertificateOrderState("ord-1", CertificateStatus.Validating, [step])),
        };

        await AssertViolationAsync(() => CertificateContract.AssertValidationStepsAreWellFormedAsync(plugin, PanelFixtures.Account), expected);
    }

    /// <summary>A download with public material only passes.</summary>
    [Fact]
    public async Task AssertDownload_WellFormed_Passes()
    {
        var certificate = await CertificateContract.AssertDownloadIsWellFormedAsync(new ScriptedCertificatePlugin(), PanelFixtures.Account);

        certificate.SerialNumber.Should().Be("0A1B2C");
    }

    /// <summary>A download that carries a private key is rejected.</summary>
    [Fact]
    public async Task AssertDownload_PrivateKey_Throws()
    {
        var plugin = new ScriptedCertificatePlugin
        {
            Download = _ => ValueResult<IssuedCertificate, PanelRefusalReason>.Done(CertificateFixtures.Issued with
            {
                ChainPem = "-----BEGIN PRIVATE KEY-----\nMIIkey\n-----END PRIVATE KEY-----",
            }),
        };

        await AssertViolationAsync(() => CertificateContract.AssertDownloadIsWellFormedAsync(plugin, PanelFixtures.Account), "private key");
    }

    /// <summary>A download before issuance must refuse with NotIssuedYet.</summary>
    [Fact]
    public async Task AssertDownloadBeforeIssue_Refused_Passes_AndSuccessThrows()
    {
        var refusing = new ScriptedCertificatePlugin
        {
            Download = _ => ValueResult<IssuedCertificate, PanelRefusalReason>.Refused(PanelRefusalReason.NotIssuedYet),
        };

        await CertificateContract.AssertDownloadBeforeIssueIsRefusedAsync(refusing, PanelFixtures.Account);
        await AssertViolationAsync(() => CertificateContract.AssertDownloadBeforeIssueIsRefusedAsync(new ScriptedCertificatePlugin(), PanelFixtures.Account), "NotIssuedYet");
    }

    /// <summary>The printed contexts hide the CSR, the approver and the contact.</summary>
    [Fact]
    public void Contexts_PrintPersonalDataMasked()
    {
        CertificateContract.AssertContextsHidePersonalData(CertificateFixtures.Order);

        var printed = CertificateFixtures.Order.ToString();
        printed.Should().NotContain("csr-fixture-401").And.NotContain(CertificateFixtures.Approver).And.NotContain(CertificateFixtures.ContactEmail);
        printed.Should().Contain("svc-42-a1");
    }

    /// <summary>The new refusal reasons are appended after the existing ones, so stored values keep their meaning.</summary>
    [Fact]
    public void RefusalReasons_AreAppended()
    {
        ((int)PanelRefusalReason.CsrInvalid).Should().Be(10);
        ((int)PanelRefusalReason.NotIssuedYet).Should().Be(14);
    }
}
