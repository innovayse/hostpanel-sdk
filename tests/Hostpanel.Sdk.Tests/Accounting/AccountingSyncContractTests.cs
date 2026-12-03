using Hostpanel.Sdk.Plugins.Accounting;
using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Host;
using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Tests.Accounting;

/// <summary>Pins the shape of the accounting sync capability: the plugin contract, its event and the paged host read.</summary>
public sealed class AccountingSyncContractTests
{
    /// <summary>The capability name is part of the manifest contract.</summary>
    [Fact]
    public void Capability_IsAccountingSync()
    {
        PluginCapabilities.AccountingSync.Should().Be("accountingSync");
    }

    /// <summary>The plugin contract has exactly one abstract operation.</summary>
    [Fact]
    public void Plugin_HasOneEventOperation()
    {
        var methods = typeof(IAccountingSyncPlugin).GetMethods();

        methods.Select(m => m.Name).Should().Equal(nameof(IAccountingSyncPlugin.OnBillingDocumentEventAsync));
        methods.Should().OnlyContain(m => m.IsAbstract);
        IAccountingSyncPlugin.MaxIdempotencyKeyLength.Should().Be(100);
    }

    /// <summary>The paged read extends the host API, which itself gains no member.</summary>
    [Fact]
    public void DocumentsApi_ExtendsHostApi_WithOneOperation()
    {
        var api = typeof(IPluginHostBillingDocumentsApi);

        api.GetInterfaces().Should().Contain(typeof(IPluginHostApi));
        api.GetMethods().Select(m => m.Name).Should().Equal(nameof(IPluginHostBillingDocumentsApi.GetBillingDocumentsAsync));
        typeof(IPluginHostApi).GetMethods().Should().NotContain(m => m.Name == "GetBillingDocumentsAsync");
        IPluginHostBillingDocumentsApi.MaxPageSize.Should().Be(100);
    }

    /// <summary>A query asks for a full first page by default.</summary>
    [Fact]
    public void Query_DefaultsToFirstFullPage()
    {
        var query = new BillingDocumentQuery(BillingDocumentKind.Invoice);

        query.Cursor.Should().BeNull();
        query.ChangedSince.Should().BeNull();
        query.PageSize.Should().Be(IPluginHostBillingDocumentsApi.MaxPageSize);
        query.ClientId.Should().BeNull();
    }

    /// <summary>Enum values are explicit and stable, so an appended value never renumbers one a plugin was built against.</summary>
    [Fact]
    public void EnumValues_AreStable()
    {
        ((int)BillingDocumentEventKind.InvoiceIssued).Should().Be(0);
        ((int)BillingDocumentEventKind.Refunded).Should().Be(6);
        ((int)BillingDocumentEventKind.CreditNoteVoided).Should().Be(8);
        ((int)BillingDocumentEventKind.CreditNoteApplied).Should().Be(9);
        ((int)BillingDocumentKind.CreditNote).Should().Be(1);
        ((int)BillingDocumentStatus.Voided).Should().Be(4);
    }

    /// <summary>No personal value of the client, and no gateway reference, shows in the printed form of an event.</summary>
    [Fact]
    public void PrintedEvent_MasksPersonalValues()
    {
        var billingEvent = AccountingSamples.RefundEvent();

        var printed = billingEvent.ToString() + billingEvent.Document.Client + billingEvent.Refund;

        printed.Should().NotContain("Jane Example")
            .And.NotContain("jane@example.test")
            .And.NotContain("GB123456789")
            .And.NotContain("1 Example Road")
            .And.NotContain("client-ref-secret")
            .And.NotContain("re_gateway_ref");
        billingEvent.Document.Client.ToString().Should().Contain(SecretMask.Text);
    }

    /// <summary>A refund event carries this refund's own amount and date, not the running total.</summary>
    [Fact]
    public void RefundEvent_CarriesOwnAmountAndDate()
    {
        var billingEvent = AccountingSamples.RefundEvent();

        billingEvent.Kind.Should().Be(BillingDocumentEventKind.Refunded);
        billingEvent.Refund!.Amount.Should().Be(5m);
        billingEvent.Refund.RefundedAt.Should().Be(new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero));
        billingEvent.Document.AmountRefunded.Should().Be(5m);
        billingEvent.Document.Lines.Single().Taxes.Single().Rate.Should().Be(20m);
    }

    /// <summary>The members added in 3.19.0 default to unknown, so a payment or refund built without them stays valid.</summary>
    [Fact]
    public void LaterMembers_DefaultToUnknown()
    {
        var at = new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero);

        new BillingPayment(1, 1m, "GBP", at, "card", 0m, null, false).ReversedPaymentId.Should().BeNull();
        var refund = new BillingRefund(2, 1m, "GBP", at, "card", null, null);
        refund.NetAmount.Should().BeNull();
        refund.TaxAmount.Should().BeNull();
    }

    /// <summary>A reversal names the payment it takes back, and a refund carries its tax split when known.</summary>
    [Fact]
    public void ReversalAndRefund_CarryTheirLinks()
    {
        var at = new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero);

        new BillingPayment(22, 12m, "GBP", at, "card", 0m, null, true, ReversedPaymentId: 21).ReversedPaymentId.Should().Be(21);
        var refund = new BillingRefund(31, 6m, "GBP", at, "card", null, 41, NetAmount: 5m, TaxAmount: 1m);
        (refund.NetAmount + refund.TaxAmount).Should().Be(refund.Amount);
    }

    /// <summary>Records compare by value, so a plugin can assert on them in its own tests.</summary>
    [Fact]
    public void Records_CompareByValue()
    {
        AccountingSamples.RefundEvent().Should().BeEquivalentTo(AccountingSamples.RefundEvent());
        new BillingTaxLine("VAT", 20m, "GB", 10m, 2m, false).Should().Be(new BillingTaxLine("VAT", 20m, "GB", 10m, 2m, false));
    }
}
