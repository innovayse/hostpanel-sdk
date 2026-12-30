namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>One offer of a plugin, as <see cref="IPluginHostSalesApi"/> answers it. Since 3.24.0.</summary>
/// <param name="Key">The plugin's name of the offer.</param>
/// <param name="ProductId">The host's id of the product, the same id as <see cref="Fulfilment.FulfilmentLine.ProductId"/>.</param>
/// <param name="Name">The product's name.</param>
/// <param name="Description">The product's description, or <see langword="null"/>.</param>
/// <param name="Price">The price of one purchase in <paramref name="Currency"/>.</param>
/// <param name="Currency">ISO 4217 code of the price.</param>
/// <param name="Active">Whether clients can buy it.</param>
/// <param name="CheckoutPath">The client portal path that leads to the normal checkout of the product, such as <c>/configure/12</c>.</param>
/// <param name="Metadata">
/// The metadata the offer was saved with, as the host stores it now, or <see langword="null"/> for none. It is the same JSON
/// object as saved but not necessarily the same text. Keep nothing secret in it: every fulfilment plugin that is told about an
/// invoice sees the metadata of all its lines (<see cref="Fulfilment.FulfilmentLine"/>).
/// </param>
public sealed record PluginOffer(
    string Key,
    int ProductId,
    string Name,
    string? Description,
    decimal Price,
    string Currency,
    bool Active,
    string CheckoutPath,
    string? Metadata);
