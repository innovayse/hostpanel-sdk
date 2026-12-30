namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>What <see cref="IPluginHostSalesApi.SaveOfferAsync"/> saves. Since 3.24.0.</summary>
/// <param name="Key">
/// The plugin's own name of the offer, unique within the plugin and fixed once saved: lower-case letters and digits joined
/// by single <c>-</c>, <c>_</c> or <c>.</c>, at most <see cref="IPluginHostSalesApi.MaxKeyLength"/> characters.
/// </param>
/// <param name="Name">The product's name, not blank, at most <see cref="IPluginHostSalesApi.MaxNameLength"/> characters.</param>
/// <param name="Description">The product's description, at most <see cref="IPluginHostSalesApi.MaxDescriptionLength"/> characters, or <see langword="null"/>.</param>
/// <param name="Price">
/// The price of one purchase in the installation's base currency: above zero, at most
/// <see cref="IPluginHostSalesApi.MaxPrice"/>, with no more decimals than that currency has. The host converts it to the
/// other currencies it offers when the offer is saved.
/// </param>
/// <param name="Active">Whether clients can buy it.</param>
/// <param name="Metadata">
/// A JSON object handed back on the paid line (<see cref="Fulfilment.FulfilmentLine.Metadata"/>), at most
/// <see cref="IPluginHostSalesApi.MaxMetadataBytes"/> UTF-8 bytes, or <see langword="null"/> for none.
/// </param>
public sealed record PluginOfferSpec(
    string Key,
    string Name,
    string? Description,
    decimal Price,
    bool Active = true,
    string? Metadata = null);
