namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>Why a sign-in could not be completed. Since 3.19.0. Values start at 1 and are only ever appended.</summary>
public enum SignInFailureReason
{
    /// <summary>The provider could not be reached or answered an error the person cannot fix.</summary>
    ProviderUnavailable = 1,

    /// <summary>The code was refused, or a token did not verify (signature, issuer, audience, expiry or nonce).</summary>
    InvalidToken = 2,

    /// <summary>The person declined at the provider, or the callback carried an <c>error</c>.</summary>
    AccessDenied = 3,

    /// <summary>The plugin lacks a setting it needs, or a setting is unusable (for example a malformed private key).</summary>
    NotConfigured = 4,

    /// <summary>The provider gave no identity the host may use (for example no verified email where one is required).</summary>
    IdentityIncomplete = 5,
}
