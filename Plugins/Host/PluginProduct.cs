namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>One product of the host's catalogue, as <see cref="IPluginHostCatalogApi.GetProductsAsync"/> answers it. Since 3.18.0.</summary>
/// <param name="Id">The host's id of the product, the same id as <see cref="PluginClientService.ProductId"/>.</param>
/// <param name="Name">The product's display name, as the host shows it to the caller.</param>
public sealed record PluginProduct(int Id, string Name);
