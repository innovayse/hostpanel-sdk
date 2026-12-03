using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Payment;

/// <summary>
/// Output of <see cref="IPaymentRefundStatePlugin.StartRefundAsync"/> and
/// <see cref="IPaymentRefundStatePlugin.GetRefundStateAsync"/>. Since 3.19.0.
/// </summary>
/// <param name="State">Where the refund stands.</param>
/// <param name="GatewayReference">
/// The gateway reference of the refund: non-empty, at most <see cref="MaxGatewayReferenceLength"/> characters, and the
/// same value for every answer about the same refund id, so the host can ask about the refund again with it.
/// </param>
public sealed record PaymentRefundResult(PaymentRefundState State, string GatewayReference)
{
    /// <summary>The longest gateway reference the host stores.</summary>
    public const int MaxGatewayReferenceLength = 256;

    /// <summary>The longest <see cref="ClaimUrl"/> the host keeps.</summary>
    public const int MaxClaimUrlLength = 2048;

    /// <summary>
    /// Gets an absolute HTTPS link the payee opens to receive a <see cref="PaymentRefundState.Pending"/> refund, or
    /// <see langword="null"/> when the payee has nothing to do. The host may show it to the client who paid and to
    /// staff, so it must not carry a credential of the merchant. A host ignores it for any other state and drops a link
    /// that <see cref="IsAcceptableClaimUrl"/> refuses.
    /// </summary>
    public Uri? ClaimUrl { get; init; }

    /// <summary>Creates a completed refund.</summary>
    /// <param name="gatewayReference">The gateway reference of the refund.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">The reference is empty or too long.</exception>
    public static PaymentRefundResult Completed(string gatewayReference)
    {
        return new PaymentRefundResult(PaymentRefundState.Completed, CheckReference(gatewayReference));
    }

    /// <summary>Creates a pending refund.</summary>
    /// <param name="gatewayReference">The gateway reference of the refund.</param>
    /// <param name="claimUrl">The absolute HTTPS link the payee opens to receive it, or <see langword="null"/>.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">The reference is empty or too long, or the link is not acceptable.</exception>
    public static PaymentRefundResult Pending(string gatewayReference, Uri? claimUrl = null)
    {
        var reference = CheckReference(gatewayReference);
        if (claimUrl is not null && !IsAcceptableClaimUrl(claimUrl))
        {
            throw new ArgumentException(
                "The claim link must be an absolute HTTPS link without user info of at most 2048 characters.",
                nameof(claimUrl));
        }

        return new PaymentRefundResult(PaymentRefundState.Pending, reference) { ClaimUrl = claimUrl };
    }

    /// <summary>Creates a pending refund that ended without paying out.</summary>
    /// <param name="gatewayReference">The gateway reference of the refund.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">The reference is empty or too long.</exception>
    public static PaymentRefundResult Failed(string gatewayReference)
    {
        return new PaymentRefundResult(PaymentRefundState.Failed, CheckReference(gatewayReference));
    }

    /// <summary>Whether a link may be kept and shown as a claim link: absolute, HTTPS, no user info, not too long.</summary>
    /// <param name="claimUrl">The link.</param>
    /// <returns><see langword="true"/> when the host may keep it.</returns>
    public static bool IsAcceptableClaimUrl(Uri claimUrl)
    {
        ArgumentNullException.ThrowIfNull(claimUrl);
        return claimUrl.IsAbsoluteUri
            && claimUrl.Scheme == Uri.UriSchemeHttps
            && string.IsNullOrEmpty(claimUrl.UserInfo)
            && claimUrl.AbsoluteUri.Length <= MaxClaimUrlLength;
    }

    /// <summary>Checks a gateway reference.</summary>
    /// <param name="gatewayReference">The reference.</param>
    /// <returns>The same reference.</returns>
    private static string CheckReference(string gatewayReference)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gatewayReference);
        if (gatewayReference.Length > MaxGatewayReferenceLength)
        {
            throw new ArgumentException("The gateway reference is longer than 256 characters.", nameof(gatewayReference));
        }

        return gatewayReference;
    }
}
