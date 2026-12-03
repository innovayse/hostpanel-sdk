using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>Input for <see cref="ILicenceProviderPlugin.RebindLicenceAsync"/>.</summary>
/// <param name="Server">The reseller account that holds the licence.</param>
/// <param name="Service">The service and its licence; <see cref="PanelService.ProvisioningRef"/> is set.</param>
/// <param name="ProductId">The vendor's product id of the licence, for a vendor that moves a licence by issuing a new one.</param>
/// <param name="Binding">The address to bind the licence to from now on.</param>
/// <param name="Reference">The host's stable reference for the service, as it was sent to the issue.</param>
public sealed record LicenceRebindContext(
    PanelServerConnection Server,
    PanelService Service,
    string ProductId,
    LicenceBinding Binding,
    string Reference);
