using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// One certificate product the certificate authority sells, as <see cref="IProvisioningCertificatePlugin.ListProductsAsync"/>
/// answers it. The host binds a catalogue product to <see cref="Id"/> and checks an order against the other members before it
/// calls the plugin.
/// </summary>
/// <param name="Id">The authority's id of the product. Not empty, stable, and listed once.</param>
/// <param name="Name">The product's display name. Not empty.</param>
/// <param name="ValidationLevel">How much the authority checks before it issues.</param>
/// <param name="Coverage">Which names one certificate covers.</param>
/// <param name="MaxSans">The most subject alternative names one certificate may carry besides the common name; 0 for a product that takes none.</param>
/// <param name="TermsMonths">The terms the product is sold for, in months, each greater than 0 and listed once. Not empty.</param>
public sealed record CertificateProduct(
    string Id,
    string Name,
    CertificateValidationLevel ValidationLevel,
    CertificateCoverage Coverage,
    int MaxSans,
    IReadOnlyList<int> TermsMonths)
{
    /// <summary>Gets the reseller cost of the shortest term when the authority reports one, or <see langword="null"/>. Set together with <see cref="Currency"/>.</summary>
    public decimal? Cost { get; init; }

    /// <summary>Gets the ISO 4217 code of <see cref="Cost"/>, three upper case letters, or <see langword="null"/>. Set together with <see cref="Cost"/>.</summary>
    public string? Currency { get; init; }
}
