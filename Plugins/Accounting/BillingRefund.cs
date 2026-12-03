using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>Money returned to the client on an invoice, in full or in part.</summary>
/// <param name="RefundId">The host's id of this refund; each part refund has its own.</param>
/// <param name="Amount">What this refund returned, positive, in <paramref name="Currency"/>; not the running total.</param>
/// <param name="Currency">The ISO 4217 alpha code.</param>
/// <param name="RefundedAt">When the refund was recorded (UTC), not when the event was delivered.</param>
/// <param name="Method">The method the money went back through, as in <see cref="BillingPayment.Method"/>.</param>
/// <param name="TransactionReference">The gateway's reference of the refund, or <see langword="null"/>.</param>
/// <param name="CreditNoteId">The credit note issued for the refund, or <see langword="null"/> when none was.</param>
/// <param name="NetAmount">
/// The part of <paramref name="Amount"/> before tax when the host knows the split (a credit note was issued for the
/// refund), otherwise <see langword="null"/>. When known, <c>NetAmount + TaxAmount = Amount</c>. Since 3.19.0.
/// </param>
/// <param name="TaxAmount">
/// The tax part of <paramref name="Amount"/> when the host knows the split, otherwise <see langword="null"/>; a plugin
/// that needs a split and gets none apportions the refund itself, for example by the invoice's tax rate. Since 3.19.0.
/// </param>
public sealed partial record BillingRefund(
    int RefundId,
    decimal Amount,
    string Currency,
    DateTimeOffset RefundedAt,
    string Method,
    [property: SecretMember] string? TransactionReference,
    int? CreditNoteId,
    decimal? NetAmount = null,
    decimal? TaxAmount = null);
