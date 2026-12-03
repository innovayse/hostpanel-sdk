using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>
/// The full state of an invoice or a credit note at one moment: enough to write it to a ledger without asking the host
/// for anything else. Amounts are in <see cref="Currency"/> and rounded as the document shows them; for a tax-exclusive
/// document <c>SubTotal + TaxTotal - CreditApplied = Total</c>, for a tax-inclusive one <c>SubTotal - CreditApplied = Total</c>.
/// </summary>
/// <param name="Kind">Invoice or credit note.</param>
/// <param name="DocumentId">The host's id of the document, unique within its <paramref name="Kind"/>.</param>
/// <param name="Number">The number the client sees on the document; never blank.</param>
/// <param name="Status">The accounting state.</param>
/// <param name="Currency">The ISO 4217 alpha code.</param>
/// <param name="IssuedAt">When the document was issued (UTC).</param>
/// <param name="DueAt">When payment is due, or <see langword="null"/> for a credit note.</param>
/// <param name="PaidAt">When an invoice was paid in full, or <see langword="null"/>.</param>
/// <param name="TaxInclusive">
/// Whether the line prices, line <see cref="BillingDocumentLine.NetAmount"/>s and <paramref name="SubTotal"/> already
/// include tax; see <see cref="BillingDocumentLine.NetAmount"/>.
/// </param>
/// <param name="SubTotal">The sum of the line <see cref="BillingDocumentLine.NetAmount"/>s: before tax on a tax-exclusive document, with tax on a tax-inclusive one.</param>
/// <param name="TaxTotal">The tax on the document, the sum of the line taxes.</param>
/// <param name="CreditApplied">Account credit applied to an invoice, <c>0</c> when none.</param>
/// <param name="Total">What the document asks for or gives back.</param>
/// <param name="AmountPaid">What has been paid on an invoice, net of reversals.</param>
/// <param name="AmountRefunded">What has been refunded on an invoice so far.</param>
/// <param name="Lines">Every line, in the order the document shows them.</param>
/// <param name="Client">Who the document is addressed to.</param>
/// <param name="RelatedInvoiceId">For a credit note, the invoice it credits; otherwise <see langword="null"/>.</param>
/// <param name="Payments">Every payment and reversal on an invoice, oldest first; empty for a credit note.</param>
/// <param name="Refunds">Every refund on an invoice, oldest first; empty for a credit note.</param>
/// <param name="Version">
/// Grows every time the document changes. A plugin that has written a higher version of the document ignores a lower one,
/// so an event that arrives late, or a backfill page read while events arrive, never overwrites a newer state.
/// </param>
public sealed record BillingDocument(
    BillingDocumentKind Kind,
    int DocumentId,
    string Number,
    BillingDocumentStatus Status,
    string Currency,
    DateTimeOffset IssuedAt,
    DateTimeOffset? DueAt,
    DateTimeOffset? PaidAt,
    bool TaxInclusive,
    decimal SubTotal,
    decimal TaxTotal,
    decimal CreditApplied,
    decimal Total,
    decimal AmountPaid,
    decimal AmountRefunded,
    IReadOnlyList<BillingDocumentLine> Lines,
    BillingParty Client,
    int? RelatedInvoiceId,
    IReadOnlyList<BillingPayment> Payments,
    IReadOnlyList<BillingRefund> Refunds,
    long Version);
