namespace Hostpanel.Sdk.Plugins.Accounting;

/// <summary>One line of a <see cref="BillingDocument"/>, with its own tax.</summary>
/// <param name="LineId">The host's id of the line, stable while the line exists on the document.</param>
/// <param name="Description">The text the client sees on the line.</param>
/// <param name="Quantity">How many units; positive.</param>
/// <param name="UnitPrice">
/// The price of one unit before discount, in the document's currency: without tax on a tax-exclusive document, with tax
/// on a tax-inclusive one (<see cref="BillingDocument.TaxInclusive"/>).
/// </param>
/// <param name="DiscountPercent">The discount on the line in percent, <c>0</c> when none.</param>
/// <param name="NetAmount">
/// The line amount after discount, in the document's currency, priced the way the document is: on a tax-exclusive document
/// it is before tax and the line costs <c>NetAmount + TaxAmount</c>; on a tax-inclusive document it already contains
/// <paramref name="TaxAmount"/>, so the amount before tax is <c>NetAmount - TaxAmount</c>. "Net" means net of discount,
/// not of tax. <see cref="BillingDocument.SubTotal"/> is the sum of these amounts in both cases.
/// </param>
/// <param name="TaxAmount">The tax on the line, the sum of <paramref name="Taxes"/>.</param>
/// <param name="Taxes">Every tax charged on the line; empty for an untaxed line.</param>
/// <param name="ProductId">The host's catalogue product the line sells, or <see langword="null"/> for a free-text line.</param>
/// <param name="ItemType">
/// A short, stable word for what the line is (<c>service</c>, <c>domain</c>, <c>addon</c>, <c>credit</c>, <c>other</c>),
/// so a plugin can map lines to ledger items; a plugin treats a word it does not know as <c>other</c>.
/// </param>
public sealed record BillingDocumentLine(
    int LineId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal NetAmount,
    decimal TaxAmount,
    IReadOnlyList<BillingTaxLine> Taxes,
    int? ProductId,
    string ItemType);
