using Hostpanel.Sdk.Plugins.Payment;

namespace Hostpanel.Sdk.Tests.Fakes;

/// <summary>
/// A payment plugin whose refunds start pending and complete once <see cref="Settle"/> is called, like a gateway whose
/// payee claims the refund later. A repeated refund id answers the first reference.
/// </summary>
internal sealed class PendingRefundPaymentPlugin : IPaymentRefundStatePlugin
{
    /// <summary>The reference first answered for each refund id.</summary>
    private readonly Dictionary<string, string> _refunds = [];

    /// <summary>The references that were paid out.</summary>
    private readonly HashSet<string> _settled = [];

    /// <summary>Gets how many refunds the fake gateway really started.</summary>
    public int StartedRefunds => _refunds.Count;

    /// <inheritdoc />
    public string CurrencyCode => "840";

    /// <summary>Marks a refund as paid out.</summary>
    /// <param name="reference">The gateway reference.</param>
    public void Settle(string reference)
    {
        _settled.Add(reference);
    }

    /// <inheritdoc />
    public Task<PaymentSession> CreatePaymentAsync(PaymentInstruction instruction, CancellationToken ct)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public Task<GatewayPaymentStatus> GetStatusAsync(string gatewayOrderId, CancellationToken ct)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public Task<PaymentRefundResult> StartRefundAsync(RefundInstruction instruction, CancellationToken ct)
    {
        if (!_refunds.TryGetValue(instruction.RefundId, out var reference))
        {
            reference = "payout-" + (_refunds.Count + 1);
            _refunds[instruction.RefundId] = reference;
        }

        return GetRefundStateAsync(instruction, reference, ct);
    }

    /// <inheritdoc />
    public Task<PaymentRefundResult> GetRefundStateAsync(
        RefundInstruction instruction, string gatewayReference, CancellationToken ct)
    {
        return Task.FromResult(_settled.Contains(gatewayReference)
            ? PaymentRefundResult.Completed(gatewayReference)
            : PaymentRefundResult.Pending(gatewayReference, new Uri("https://pay.example.com/claim/" + gatewayReference)));
    }
}
