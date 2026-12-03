namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>Mapped state of a gateway payment.</summary>
public enum GatewayPaymentState
{
    /// <summary>The payment is not finished yet (session open, or authorization in progress).</summary>
    Pending = 0,

    /// <summary>Funds were captured; the payment is complete.</summary>
    Paid = 1,

    /// <summary>The payment was declined, cancelled, refunded, or the session is unknown to the gateway.</summary>
    Declined = 2,

    /// <summary>
    /// Funds were captured and later taken back without a refund from the host: the payment failed after the gateway had
    /// confirmed it, or the payer charged it back. A plugin answers it only when the gateway itself says so; a refund the
    /// host asked for through <c>RefundAsync</c> stays <see cref="Declined"/> or <see cref="Paid"/> as before. A host that
    /// knows this value reverses the payment it recorded and reopens the invoice; a host built on an earlier version treats
    /// it like any other state that is not <see cref="Paid"/>, so a plugin that relies on the reopening sets
    /// <c>minHostVersion</c> to the first host release that handles it. Added in 3.19.0.
    /// </summary>
    Reversed = 3,
}
