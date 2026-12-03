using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Fraud;

/// <summary>
/// The billing address of a request, as far as the host has one. Every member is optional; the generated <c>ToString</c>
/// masks the members that identify a person.
/// </summary>
/// <param name="Line1">The first street line.</param>
/// <param name="Line2">The second street line.</param>
/// <param name="City">The city.</param>
/// <param name="Region">The ISO 3166-2 subdivision code without the country prefix, for example <c>CA</c>.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Country">The ISO 3166-1 alpha-2 country code, upper case.</param>
public sealed partial record FraudScoringAddress(
    [property: SecretMember] string? Line1,
    [property: SecretMember] string? Line2,
    [property: SecretMember] string? City,
    string? Region,
    [property: SecretMember] string? PostalCode,
    string? Country);
