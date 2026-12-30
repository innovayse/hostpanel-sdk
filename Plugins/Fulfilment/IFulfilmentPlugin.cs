namespace Hostpanel.Sdk.Plugins.Fulfilment;

/// <summary>
/// Contract for a fulfilment plugin: one of type <see cref="Enums.PluginType.Fulfilment"/>, or of any type that declares
/// <see cref="Manifest.PluginCapabilities.Fulfilment"/>. The host records a
/// fulfilment row in the payment's own transaction and delivers it here at least once, with
/// retries; every method must therefore be idempotent on <c>InvoiceId</c>. A thrown exception
/// marks the attempt failed and schedules a retry; returning normally marks it done.
/// </summary>
public interface IFulfilmentPlugin
{
    /// <summary>An invoice with at least one digital line was paid.</summary>
    /// <param name="context">The invoice, its client and its lines.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the products are fulfilled.</returns>
    Task OnInvoicePaidAsync(InvoicePaidContext context, CancellationToken ct);

    /// <summary>Called before a refund moves money: how much of this invoice may still be refunded?</summary>
    /// <param name="context">The invoice and the amount the admin asked for.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The cap; the host takes the smallest cap across plugins.</returns>
    Task<RefundAdvice> AdviseRefundAsync(RefundAdviceContext context, CancellationToken ct);

    /// <summary>
    /// Money moved back; reverse the fulfilment. Called again for every further refund of the same invoice:
    /// <see cref="InvoiceRefundedContext.RefundedAmount"/> is cumulative, everything refunded so far, so bring what was
    /// delivered in line with that total rather than taking it off once more.
    /// </summary>
    /// <param name="context">The invoice and the refunded amount.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the reversal is done.</returns>
    Task OnInvoiceRefundedAsync(InvoiceRefundedContext context, CancellationToken ct);

    /// <summary>A renewal invoice passed its grace period unpaid.</summary>
    /// <param name="context">The lapsed invoice and its lines.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the lapse is applied.</returns>
    Task OnSubscriptionLapsedAsync(SubscriptionLapsedContext context, CancellationToken ct);

    /// <summary>
    /// A client's service moved to another plan or its quantity changed. Since 3.12.0. The default does nothing, so a plugin
    /// built on an earlier version loads and is simply not told; a plugin that fulfils plan dependent products overrides it.
    /// Idempotent on <see cref="ServicePlanChangedContext.IdempotencyKey"/>.
    /// </summary>
    /// <param name="context">The service, its client, the line before and after, and the kind of change.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the change is applied; the default completes at once.</returns>
    Task OnServicePlanChangedAsync(ServicePlanChangedContext context, CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}
