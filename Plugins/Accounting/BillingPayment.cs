using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>A payment recorded against an invoice, or the reversal of one.</summary>
/// <param name="PaymentId">The host's id of the entry; a reversal has its own id.</param>
/// <param name="Amount">The amount, positive, in <paramref name="Currency"/>.</param>
/// <param name="Currency">The ISO 4217 alpha code.</param>
/// <param name="ReceivedAt">When the money was received or reversed (UTC), as recorded, not when the event was delivered.</param>
/// <param name="Method">The payment method's stable id: a gateway plugin id, or <c>credit</c>, <c>bankTransfer</c>, <c>manual</c>.</param>
/// <param name="Fees">The gateway fees on the payment, <c>0</c> when unknown.</param>
/// <param name="TransactionReference">The gateway's reference, or <see langword="null"/>.</param>
/// <param name="IsReversal">Whether this entry takes back an earlier payment.</param>
/// <param name="ReversedPaymentId">
/// For a reversal, the <see cref="PaymentId"/> of the payment it takes back when the host knows it; otherwise
/// <see langword="null"/>. Always <see langword="null"/> for a payment. Since 3.19.0.
/// </param>
public sealed partial record BillingPayment(
    int PaymentId,
    decimal Amount,
    string Currency,
    DateTimeOffset ReceivedAt,
    string Method,
    decimal Fees,
    [property: SecretMember] string? TransactionReference,
    bool IsReversal,
    int? ReversedPaymentId = null);
