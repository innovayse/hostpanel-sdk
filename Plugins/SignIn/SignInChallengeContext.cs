using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>The values the host generated for one sign-in attempt. Since 3.19.0.</summary>
/// <param name="RedirectUri">The host's absolute callback address for this plugin; the operator registers it at the provider.</param>
/// <param name="State">Opaque, unguessable, single-use value the plugin passes as <c>state</c> unchanged.</param>
/// <param name="Nonce">Opaque, unguessable value the plugin passes as <c>nonce</c> where the provider supports one.</param>
/// <param name="CodeChallenge">The PKCE S256 challenge (base64url of SHA-256 of the verifier) the plugin passes as <c>code_challenge</c> where the provider supports PKCE.</param>
/// <param name="LoginHint">An email to suggest to the provider, or <see langword="null"/>.</param>
public sealed partial record SignInChallengeContext(
    Uri RedirectUri,
    [property: SecretMember] string State,
    [property: SecretMember] string Nonce,
    string CodeChallenge,
    [property: SecretMember] string? LoginHint)
{
    /// <summary>The PKCE method of <see cref="CodeChallenge"/>; always <c>S256</c>.</summary>
    public const string CodeChallengeMethod = "S256";
}
