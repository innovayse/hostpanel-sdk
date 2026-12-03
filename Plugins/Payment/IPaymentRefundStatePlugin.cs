namespace Hostpanel.Sdk.Plugins.Payment;

/// <summary>
/// Optional capability of a payment plugin whose refunds may finish later than the call that starts them, for example
/// a payout the payee has to claim, or a payout that is queued. A plugin opts in by implementing this interface on its
/// payment class beside <see cref="IPaymentPlugin"/>, which does not change, so a plugin written before it compiles,
/// loads and refunds exactly as before. The host checks for the interface at run time and then calls
/// <see cref="StartRefundAsync"/> instead of <see cref="IPaymentPlugin.RefundAsync(RefundInstruction, CancellationToken)"/>.
/// Since 3.19.0; a plugin that relies on it sets <c>minHostVersion</c> to the first host release that has it.
/// <para>
/// The host holds a pending refund's amount as reserved, so the same money is never refunded twice, and asks
/// <see cref="GetRefundStateAsync"/> again (on a schedule, and whenever the plugin asks the host to re-read the order)
/// until the refund is completed or failed.
/// </para>
/// </summary>
public interface IPaymentRefundStatePlugin : IPaymentPlugin
{
    /// <summary>
    /// Starts a refund. The retry rules of <see cref="IPaymentPlugin.RefundAsync(RefundInstruction, CancellationToken)"/>
    /// apply unchanged: <see cref="RefundInstruction.RefundId"/> is the idempotency key, and a repeat with the same id
    /// must never refund twice and answers the same <see cref="PaymentRefundResult.GatewayReference"/>. Answers
    /// <see cref="Enums.PaymentRefundState.Completed"/> or <see cref="Enums.PaymentRefundState.Pending"/>; a refusal by
    /// the gateway throws, as with the other overloads.
    /// </summary>
    /// <param name="instruction">The order, the amount in minor units and the stable refund id.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Where the refund stands, with its gateway reference.</returns>
    Task<PaymentRefundResult> StartRefundAsync(RefundInstruction instruction, CancellationToken ct);

    /// <summary>
    /// Reads where a started refund stands. Changes nothing at the gateway. Throws only when the state is unknown, for
    /// example when the gateway could not be reached; the host then asks again later.
    /// </summary>
    /// <param name="instruction">The same instruction the refund was started with.</param>
    /// <param name="gatewayReference">The reference <see cref="StartRefundAsync"/> answered.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Where the refund stands, with the same gateway reference.</returns>
    Task<PaymentRefundResult> GetRefundStateAsync(
        RefundInstruction instruction, string gatewayReference, CancellationToken ct);
}
