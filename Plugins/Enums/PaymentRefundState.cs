namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>Where a refund stands at the gateway. Values start at 1; 0 is not a state. Since 3.19.0.</summary>
public enum PaymentRefundState
{
    /// <summary>The money has left the merchant: the refund is done and the host records it as refunded.</summary>
    Completed = 1,

    /// <summary>
    /// The gateway accepted the refund but has not paid it out yet, for example because the payee still has to claim
    /// it or a payout is still queued. The host holds the amount as reserved and asks again later.
    /// </summary>
    Pending = 2,

    /// <summary>
    /// A refund that was pending ended without paying out (it expired or was cancelled at the gateway). The host
    /// releases the reserved amount; no money moved.
    /// </summary>
    Failed = 3,
}
