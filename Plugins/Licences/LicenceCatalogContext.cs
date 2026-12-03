using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>Input for <see cref="ILicenceProviderPlugin.ListLicenceProductsAsync"/>.</summary>
/// <param name="Server">The reseller account whose products are wanted.</param>
public sealed record LicenceCatalogContext(PanelServerConnection Server);
