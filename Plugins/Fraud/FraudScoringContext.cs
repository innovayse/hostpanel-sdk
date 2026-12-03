using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Fraud;

/// <summary>
/// What <see cref="IFraudScoringPlugin.ScoreAsync"/> is asked about: a registration or an order that does not exist yet.
/// The generated <c>ToString</c> masks the IP address, the e-mail address and the order reference.
/// </summary>
/// <param name="Event">Whether a registration or an order is being checked.</param>
/// <param name="IpAddress">The caller's IP address in presentation form (IPv4 or IPv6).</param>
/// <param name="Email">The e-mail address, trimmed and lower case, or <see langword="null"/> when none is known.</param>
/// <param name="EmailDomain">
/// The domain of <paramref name="Email"/>, lower case and without the <c>@</c>, or <see langword="null"/> when there is no
/// address. It is given apart so a plugin that needs no more than the domain never has to touch the address.
/// </param>
/// <param name="BillingCountry">The billing country (ISO 3166-1 alpha-2, upper case), or <see langword="null"/>.</param>
/// <param name="Billing">The billing address, or <see langword="null"/> when the host has none for the request.</param>
/// <param name="OrderReference">
/// The host's reference of the order, or <see langword="null"/> for a registration and for an order scored before it is
/// numbered.
/// </param>
/// <param name="Amount">The order total, not negative, or <see langword="null"/> when not known.</param>
/// <param name="Currency">The ISO 4217 alpha code of <paramref name="Amount"/>, or <see langword="null"/>.</param>
public sealed partial record FraudScoringContext(
    FraudScoringEvent Event,
    [property: SecretMember] string IpAddress,
    [property: SecretMember] string? Email,
    string? EmailDomain,
    string? BillingCountry,
    FraudScoringAddress? Billing,
    [property: SecretMember] string? OrderReference,
    decimal? Amount,
    string? Currency);
