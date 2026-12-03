namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>
/// One tax charged on a document line. A line may carry several (for example a state and a city tax); a reverse-charged
/// line carries one with a rate of zero and <paramref name="ReverseCharge"/> set.
/// </summary>
/// <param name="Name">The tax as the host names it (for example "VAT" or "Sales tax"); never blank.</param>
/// <param name="Rate">The rate in percent, for example <c>20</c> for 20 %.</param>
/// <param name="Jurisdiction">
/// Where the tax is due: an ISO 3166-1 alpha-2 country code, optionally followed by <c>-</c> and a region code (for example
/// <c>US-CA</c>); <see langword="null"/> when the host does not record it.
/// </param>
/// <param name="TaxableAmount">The amount the tax is charged on, in the document's currency.</param>
/// <param name="Amount">The tax charged, in the document's currency, rounded as the document shows it.</param>
/// <param name="ReverseCharge">Whether the tax is not charged because the buyer accounts for it.</param>
public sealed record BillingTaxLine(
    string Name,
    decimal Rate,
    string? Jurisdiction,
    decimal TaxableAmount,
    decimal Amount,
    bool ReverseCharge);
