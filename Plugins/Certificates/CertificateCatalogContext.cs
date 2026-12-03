using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>Input for <see cref="IProvisioningCertificatePlugin.ListProductsAsync"/>.</summary>
/// <param name="Server">The certificate authority account whose catalogue is wanted.</param>
public sealed record CertificateCatalogContext(PanelServerConnection Server);
