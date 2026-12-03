using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// The organization and its contact for an organization or extended validation order. The host collects it with the order and
/// passes it unchanged; the contact members are personal data, print masked, and a plugin never logs them.
/// </summary>
/// <param name="OrganizationName">The registered name of the organization.</param>
/// <param name="AddressLine">The street address. Printed masked.</param>
/// <param name="City">The city.</param>
/// <param name="Region">The state or region, or <see langword="null"/>.</param>
/// <param name="PostalCode">The postal code, or <see langword="null"/>. Printed masked.</param>
/// <param name="CountryCode">The ISO 3166-1 alpha-2 country code, upper case.</param>
/// <param name="Phone">The organization's phone number. Printed masked.</param>
/// <param name="ContactName">
/// The full name of the person the authority calls to verify the order. Printed masked. Kept for compatibility: a plugin
/// whose authority takes the name in parts prefers <see cref="GivenName"/> and <see cref="FamilyName"/> when both are set,
/// and falls back to this value otherwise.
/// </param>
/// <param name="ContactEmail">The e-mail address of that person. Printed masked.</param>
/// <param name="ContactPhone">The phone number of that person. Printed masked.</param>
public sealed partial record CertificateOrganizationContact(
    string OrganizationName,
    [property: SecretMember] string AddressLine,
    string City,
    string? Region,
    [property: SecretMember] string? PostalCode,
    string CountryCode,
    [property: SecretMember] string Phone,
    [property: SecretMember] string ContactName,
    [property: SecretMember] string ContactEmail,
    [property: SecretMember] string ContactPhone)
{
    /// <summary>
    /// Gets the given (first) name of the contact person, or <see langword="null"/> when the host did not collect the name in
    /// parts. Printed masked. A plugin prefers it, with <see cref="FamilyName"/>, over <see cref="ContactName"/>. Optional and
    /// null by default, so a caller built on an earlier version still compiles. Since 3.19.0.
    /// </summary>
    [SecretMember]
    public string? GivenName { get; init; }

    /// <summary>
    /// Gets the family (last) name of the contact person, or <see langword="null"/> when the host did not collect the name in
    /// parts. Printed masked. A plugin prefers it, with <see cref="GivenName"/>, over <see cref="ContactName"/>. Optional and
    /// null by default. Since 3.19.0.
    /// </summary>
    [SecretMember]
    public string? FamilyName { get; init; }

    /// <summary>
    /// Gets the organization's division (department), for an authority whose order API asks for it as part of the organization
    /// record, or <see langword="null"/> for none. It is not a certificate field: the CA/Browser Forum Baseline Requirements
    /// (Ballot SC47) forbid <c>organizationalUnitName</c> in publicly-trusted TLS certificates, so a plugin never sends it as
    /// the subject OU of a TLS certificate. Optional and null by default. Since 3.19.0.
    /// </summary>
    public string? OrganizationDivision { get; init; }
}
