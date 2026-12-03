namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>The billing address of a <see cref="BillingParty"/>, as it stands on the client. Every part may be absent.</summary>
/// <param name="Line1">The first street line.</param>
/// <param name="Line2">The second street line.</param>
/// <param name="City">The city.</param>
/// <param name="Region">The state, province or region.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="CountryCode">The ISO 3166-1 alpha-2 country code, upper case.</param>
public sealed record BillingAddress(
    string? Line1,
    string? Line2,
    string? City,
    string? Region,
    string? PostalCode,
    string? CountryCode);
