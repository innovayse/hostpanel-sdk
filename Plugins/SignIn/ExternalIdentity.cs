using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>
/// A person the provider vouched for. The host links it by <see cref="Subject"/> within the plugin's
/// <see cref="ISignInPlugin.ProviderKey"/>, never by email alone. Since 3.19.0.
/// </summary>
/// <param name="Subject">The provider's stable, never reassigned id of the person, independent of the plugin's client registration where the provider offers one (the id_token <c>sub</c>, a tenant-qualified object id, or the user id where there is no OpenID Connect). At most <see cref="SignInLimits.MaxSubjectLength"/> characters.</param>
/// <param name="Email">The person's email, or <see langword="null"/> when the provider gave none.</param>
/// <param name="EmailVerified">
/// True only when the provider itself asserts the email is verified for this person. The host matches an existing
/// client by email only when this is true.
/// </param>
/// <param name="GivenName">Given name, or <see langword="null"/>.</param>
/// <param name="FamilyName">Family name, or <see langword="null"/>.</param>
public sealed partial record ExternalIdentity(
    string Subject,
    [property: SecretMember] string? Email,
    bool EmailVerified,
    [property: SecretMember] string? GivenName,
    [property: SecretMember] string? FamilyName);
