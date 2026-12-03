namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>
/// Optional contract of a plugin that lets people sign in with an external identity provider (the
/// <see cref="Manifest.PluginCapabilities.SignIn"/> capability; usually an <see cref="Enums.PluginType.App"/> plugin).
/// Since 3.19.0.
/// </summary>
/// <remarks>
/// <para>
/// The host owns the whole flow around the two calls: it creates the <c>state</c>, the <c>nonce</c> and the PKCE
/// verifier, stores them server side bound to the browser, accepts the callback, refuses a state it does not know or has
/// already used, and only then calls <see cref="CompleteAsync"/>. The plugin keeps no flow state of its own.
/// </para>
/// <para>
/// The plugin talks only to its provider: it builds the authorization address, exchanges the code, verifies the answer
/// (for OpenID Connect the id_token signature against the provider's published keys, the issuer, the audience, the expiry
/// and the nonce) and answers a <see cref="ExternalIdentity"/>. The host decides what the identity maps to: a client signs
/// in only through an identity already linked to it, links a new one only while signed in, and is matched by email only
/// when the identity's email is verified. A plugin never decides about accounts.
/// </para>
/// <para>Secrets (client secrets, private keys, codes, tokens) are never logged, thrown or returned.</para>
/// </remarks>
public interface ISignInPlugin
{
    /// <summary>
    /// Short lower-case name of the provider, stable forever (for example <c>"google"</c>); the host stores it with
    /// every linked identity, so a change unlinks everyone. At most <see cref="SignInLimits.MaxProviderKeyLength"/>
    /// characters of <c>a-z</c>, <c>0-9</c> and <c>-</c>.
    /// </summary>
    string ProviderKey { get; }

    /// <summary>
    /// Whether the plugin has the settings it needs. The host shows the sign-in button only when this is true. It must not
    /// contact the provider.
    /// </summary>
    bool IsConfigured { get; }

    /// <summary>Builds the provider's authorization address for one sign-in attempt. It must not contact the provider beyond reading its public metadata.</summary>
    /// <param name="context">The values the host generated for this attempt.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Where to send the browser and how the provider answers.</returns>
    Task<SignInChallenge> CreateChallengeAsync(SignInChallengeContext context, CancellationToken ct);

    /// <summary>
    /// Exchanges the authorization code and verifies the answer. Called once per attempt, after the host has checked and
    /// consumed the state. A provider that cannot be reached, a token that does not verify, or a nonce that does not match
    /// answers a failure; the host then keeps the person signed out.
    /// </summary>
    /// <param name="context">The callback values and the attempt's stored secrets.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The verified identity or the reason it could not be verified.</returns>
    Task<SignInResult> CompleteAsync(SignInCallbackContext context, CancellationToken ct);
}
