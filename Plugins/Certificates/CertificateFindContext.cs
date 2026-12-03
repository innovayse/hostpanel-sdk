using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>Input for <see cref="IProvisioningCertificatePlugin.FindOrderAsync"/>.</summary>
/// <param name="Server">The certificate authority account.</param>
/// <param name="ServiceReference">The reference an earlier <see cref="CertificateOrderContext.ServiceReference"/> carried.</param>
public sealed record CertificateFindContext(PanelServerConnection Server, string ServiceReference);
