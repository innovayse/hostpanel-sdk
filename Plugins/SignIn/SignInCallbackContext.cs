using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>
/// One callback, after the host has matched and consumed its state. Since 3.19.0.
/// </summary>
/// <param name="RedirectUri">The same callback address the challenge used; token endpoints require it again.</param>
/// <param name="Code">The authorization code from the callback.</param>
/// <param name="CodeVerifier">The attempt's PKCE verifier.</param>
/// <param name="Nonce">The attempt's nonce; an id_token whose <c>nonce</c> differs is refused.</param>
/// <param name="Parameters">
/// Every other value of the callback by name (query or form), for providers that send more than the code, such as the
/// one-time <c>user</c> form field of a first Apple sign-in. Never contains <c>code</c> or <c>state</c>.
/// </param>
public sealed partial record SignInCallbackContext(
    Uri RedirectUri,
    [property: SecretMember] string Code,
    [property: SecretMember] string CodeVerifier,
    [property: SecretMember] string Nonce,
    [property: SecretMember] IReadOnlyDictionary<string, string> Parameters);
