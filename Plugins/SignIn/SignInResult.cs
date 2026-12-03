using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>The answer of <see cref="ISignInPlugin.CompleteAsync"/>: an identity or a reason. Since 3.19.0.</summary>
public sealed record SignInResult
{
    /// <summary>Initializes the result; use <see cref="Succeeded"/> or <see cref="Failed"/>.</summary>
    /// <param name="identity">The verified identity, or <see langword="null"/> on failure.</param>
    /// <param name="failure">The failure reason, or <see langword="null"/> on success.</param>
    private SignInResult(ExternalIdentity? identity, SignInFailureReason? failure)
    {
        Identity = identity;
        Failure = failure;
    }

    /// <summary>The verified identity; set exactly when <see cref="Failure"/> is <see langword="null"/>.</summary>
    public ExternalIdentity? Identity { get; }

    /// <summary>Why the sign-in failed; set exactly when <see cref="Identity"/> is <see langword="null"/>.</summary>
    public SignInFailureReason? Failure { get; }

    /// <summary>A verified identity.</summary>
    /// <param name="identity">The identity the provider vouched for.</param>
    /// <returns>A successful result.</returns>
    public static SignInResult Succeeded(ExternalIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        return new SignInResult(identity, null);
    }

    /// <summary>A failed sign-in.</summary>
    /// <param name="reason">Why it failed.</param>
    /// <returns>A failed result.</returns>
    public static SignInResult Failed(SignInFailureReason reason)
    {
        return new SignInResult(null, reason);
    }
}
