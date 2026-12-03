using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>Where the host sends the browser for one sign-in attempt. Since 3.19.0.</summary>
/// <param name="AuthorizationUrl">The provider's absolute HTTPS authorization address with every parameter in its query.</param>
/// <param name="ResponseMode">How the provider returns to the host's callback.</param>
public sealed record SignInChallenge(Uri AuthorizationUrl, SignInResponseMode ResponseMode);
