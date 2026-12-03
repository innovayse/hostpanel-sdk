using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>
/// One change to a billing document, delivered to an <see cref="IAccountingSyncPlugin"/>. It carries the document as it
/// stood right after the change, so a plugin never has to read it back.
/// </summary>
/// <param name="IdempotencyKey">
/// Identifies this one change: at most <see cref="IAccountingSyncPlugin.MaxIdempotencyKeyLength"/> characters of
/// <c>A-Z a-z 0-9 : . _ -</c>, built from host ids only, so it carries no personal data and is safe to forward as a
/// vendor's idempotency header. Delivery is at least once, so the same change can arrive again with the same key; a
/// plugin that has applied it answers normally without applying it twice.
/// </param>
/// <param name="Kind">What happened.</param>
/// <param name="OccurredAt">When it happened in the host (UTC), not when it was delivered.</param>
/// <param name="Document">The document right after the change.</param>
/// <param name="Payment">
/// For <see cref="BillingDocumentEventKind.PaymentRecorded"/> and <see cref="BillingDocumentEventKind.PaymentReversed"/>,
/// the entry; otherwise <see langword="null"/>.
/// </param>
/// <param name="Refund">
/// For <see cref="BillingDocumentEventKind.Refunded"/>, this refund with its own amount and date; otherwise
/// <see langword="null"/>.
/// </param>
public sealed record BillingDocumentEvent(
    string IdempotencyKey,
    BillingDocumentEventKind Kind,
    DateTimeOffset OccurredAt,
    BillingDocument Document,
    BillingPayment? Payment,
    BillingRefund? Refund);
