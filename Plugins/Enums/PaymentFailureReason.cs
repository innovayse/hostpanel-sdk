namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// Why a gateway did not take a payment, in the host's terms, carried by <see cref="Payment.GatewayPaymentStatus.FailureReason"/>.
/// A plugin maps its gateway's own error or decline code to one of these values; the host turns the value into a sentence in
/// the client's language, so a plugin never sends the gateway's own text to the client. Use
/// <see cref="Declined"/> when the gateway gives a code that fits no other value. The values start at 1 and 0 is not
/// valid. New values are only ever appended. Since 3.19.0.
/// </summary>
public enum PaymentFailureReason
{
    /// <summary>The payment was declined for a reason the gateway did not specify or that fits no other value.</summary>
    Declined = 1,

    /// <summary>The payment method has too little funds or credit for the amount.</summary>
    InsufficientFunds = 2,

    /// <summary>The card or payment method has expired.</summary>
    ExpiredPaymentMethod = 3,

    /// <summary>The card number, security code or other payment details were rejected as incorrect.</summary>
    InvalidPaymentDetails = 4,

    /// <summary>The payer did not complete, or failed, the issuer's authentication step (for example 3-D Secure).</summary>
    AuthenticationFailed = 5,

    /// <summary>The payment was blocked by a fraud or risk check.</summary>
    FraudSuspected = 6,

    /// <summary>A spending, frequency or amount limit of the payment method or the issuer was reached.</summary>
    LimitExceeded = 7,

    /// <summary>The payment method, card type or currency is not supported for this payment.</summary>
    PaymentMethodNotSupported = 8,

    /// <summary>The payment method is blocked, lost, stolen or closed.</summary>
    PaymentMethodBlocked = 9,

    /// <summary>The gateway or the issuer could not process the payment because of a technical error; a retry may succeed.</summary>
    ProcessingError = 10,
}
