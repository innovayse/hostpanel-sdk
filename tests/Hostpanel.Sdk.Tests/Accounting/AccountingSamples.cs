using Hostpanel.Sdk.Plugins.Accounting;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Tests.Accounting;

/// <summary>Sample billing documents and events for the accounting sync tests.</summary>
internal static class AccountingSamples
{
    /// <summary>A part refund of 5.00 on a paid, VAT-taxed invoice of 12.00.</summary>
    /// <returns>The event.</returns>
    public static BillingDocumentEvent RefundEvent()
    {
        var paidAt = new DateTimeOffset(2026, 11, 1, 9, 0, 0, TimeSpan.Zero);
        var refundedAt = new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero);
        var tax = new BillingTaxLine("VAT", 20m, "GB", 10m, 2m, false);
        var line = new BillingDocumentLine(11, "Hosting", 1m, 10m, 0m, 10m, 2m, [tax], 36, "service");
        var client = new BillingParty(
            7,
            "client-ref-secret",
            "Jane Example",
            null,
            "jane@example.test",
            "GB123456789",
            new BillingAddress("1 Example Road", null, "London", null, "N1 1AA", "GB"));
        var payment = new BillingPayment(21, 12m, "GBP", paidAt, "card", 0m, "pi_gateway_ref", false);
        var refund = new BillingRefund(31, 5m, "GBP", refundedAt, "card", "re_gateway_ref", null);
        var document = new BillingDocument(
            BillingDocumentKind.Invoice,
            1001,
            "1001",
            BillingDocumentStatus.PartiallyRefunded,
            "GBP",
            paidAt.AddDays(-1),
            paidAt.AddDays(13),
            paidAt,
            false,
            10m,
            2m,
            0m,
            12m,
            12m,
            5m,
            [line],
            client,
            null,
            [payment],
            [refund],
            4);

        return new BillingDocumentEvent("billing:invoice:1001:refund:31", BillingDocumentEventKind.Refunded, refundedAt, document, null, refund);
    }
}
