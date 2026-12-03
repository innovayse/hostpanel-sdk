namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>
/// Optional contract of a plugin that keeps an accounting ledger in step with the host's billing documents (the
/// <see cref="Manifest.PluginCapabilities.AccountingSync"/> capability; any plugin type may declare it, usually an
/// <see cref="Enums.PluginType.App"/>). Since 3.19.0.
/// </summary>
/// <remarks>
/// <para>
/// Delivery is the host's outbox, the same at-least-once model as fulfilment: the host records one delivery per enabled
/// plugin in the very transaction that changes the document, then delivers it with retries and back-off. A thrown
/// exception, or no answer within the host's call timeout, fails the attempt and schedules a retry; returning normally
/// marks the delivery done. A plugin must therefore be idempotent on <see cref="BillingDocumentEvent.IdempotencyKey"/>.
/// A plugin that is disabled when an event happens is not told about it; it repairs the gap with a backfill.
/// </para>
/// <para>
/// For one plugin the events of one document arrive in the order they happened: a later event waits while an earlier one
/// for the same document is not done. Events of different documents may interleave. A credit note is its own document,
/// so its events may arrive before the last event of the invoice it credits; <see cref="BillingDocument.Version"/> tells
/// which state is newer.
/// </para>
/// <para>
/// To load what existed before the plugin was enabled, or to repair after an outage, the plugin reads the documents page
/// by page through <see cref="Host.IPluginHostBillingDocumentsApi"/>.
/// </para>
/// </remarks>
public interface IAccountingSyncPlugin
{
    /// <summary>The longest <see cref="BillingDocumentEvent.IdempotencyKey"/> the host sends.</summary>
    const int MaxIdempotencyKeyLength = 100;

    /// <summary>A billing document changed.</summary>
    /// <param name="billingEvent">What changed and the document after the change.</param>
    /// <param name="ct">Cancellation token; it also carries the host's call timeout.</param>
    /// <returns>A task that completes when the change is in the ledger, or is known not to need writing.</returns>
    Task OnBillingDocumentEventAsync(BillingDocumentEvent billingEvent, CancellationToken ct);
}
