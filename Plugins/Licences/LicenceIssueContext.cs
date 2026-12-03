using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>
/// Input for <see cref="ILicenceProviderPlugin.IssueLicenceAsync"/>. The host chooses <see cref="Reference"/> and stores it
/// with the binding before it calls the plugin, so a retry of the same issue sends the same reference and the same binding:
/// that is what makes the call idempotent.
/// </summary>
/// <param name="Server">The reseller account to issue the licence on.</param>
/// <param name="Service">The service the licence is for; <see cref="PanelService.ProvisioningRef"/> is <see langword="null"/>.</param>
/// <param name="Client">The client the licence is for.</param>
/// <param name="ProductId">The vendor's product id, as <see cref="ILicenceProviderPlugin.ListLicenceProductsAsync"/> returned it in <see cref="LicenceProduct.Id"/>.</param>
/// <param name="Binding">The address to bind the licence to.</param>
/// <param name="Reference">The host's stable reference for the service, unchanged across retries. A vendor that stores a note or an order reference on a licence keeps it there, so the plugin can tell its own earlier attempt from a licence somebody else holds. Not a secret.</param>
public sealed record LicenceIssueContext(
    PanelServerConnection Server,
    PanelService Service,
    PanelClientRef Client,
    string ProductId,
    LicenceBinding Binding,
    string Reference);
