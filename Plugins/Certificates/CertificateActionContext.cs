using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>Input for <see cref="IProvisioningCertificatePlugin.CancelAsync"/> and <see cref="IProvisioningCertificatePlugin.RevokeAsync"/>.</summary>
/// <param name="Server">The certificate authority account.</param>
/// <param name="Service">The service; <see cref="PanelService.ProvisioningRef"/> is the order's reference.</param>
/// <param name="Reason">The host's reason, for the authority's records; never shown to the client.</param>
public sealed record CertificateActionContext(PanelServerConnection Server, PanelService Service, string Reason);
