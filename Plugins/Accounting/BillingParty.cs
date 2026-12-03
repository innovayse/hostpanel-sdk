using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>
/// The billing identity of the client a document is addressed to: what a ledger needs to keep one customer per client,
/// and nothing more. No phone number, password, note or payment method is shared. Every personal value is a
/// <see cref="SecretMemberAttribute"/>, so it never shows in the printed form of the record or a log line built from it.
/// </summary>
/// <param name="ClientId">The host's client id; stable for the life of the client, so a plugin keys its customer on it.</param>
/// <param name="ClientRef">
/// The plugin's own opaque reference to the client, the same value an endpoint call of this plugin for this client carries
/// in <see cref="Endpoints.PluginCaller.ClientRef"/>.
/// </param>
/// <param name="DisplayName">The name the client is billed under: the company name when there is one, else the person's name.</param>
/// <param name="CompanyName">The company name, or <see langword="null"/>.</param>
/// <param name="Email">The billing e-mail address, or <see langword="null"/>.</param>
/// <param name="TaxId">The client's tax registration number (for example a VAT number), or <see langword="null"/>.</param>
/// <param name="Address">The billing address, or <see langword="null"/> when none is recorded.</param>
public sealed partial record BillingParty(
    int ClientId,
    [property: SecretMember] string ClientRef,
    [property: SecretMember] string DisplayName,
    [property: SecretMember] string? CompanyName,
    [property: SecretMember] string? Email,
    [property: SecretMember] string? TaxId,
    [property: SecretMember] BillingAddress? Address);
