using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// Input for <see cref="IProvisioningCertificatePlugin.OrderAsync"/>. <see cref="ServiceReference"/> is the idempotency key:
/// the host chooses and stores it before the first call, so a retry sends the same one. The CSR prints masked and is never
/// logged. The contract has no member for a private key, and a host never sends one.
/// </summary>
/// <param name="Server">The certificate authority account to order on.</param>
/// <param name="Service">The service the certificate is for; <see cref="PanelService.ProvisioningRef"/> is <see langword="null"/>.</param>
/// <param name="ServiceReference">
/// The host's stable reference of this order: unique per order and the same on every retry. A plugin sends it to the
/// authority as the order's own reference when the authority has one, so <see cref="IProvisioningCertificatePlugin.FindOrderAsync"/>
/// can search by it. When the authority cannot search by a reference of the reseller, the plugin writes the mapping from this
/// reference to the authority's order id to its <see cref="Store.IPluginStore"/> before it reports success, and writes a
/// placeholder entry before it places the order, so a retry after a lost answer finds the order and never buys twice.
/// </param>
/// <param name="Client">The client the certificate is for.</param>
/// <param name="ProductId">The product, as <see cref="CertificateProduct.Id"/>.</param>
/// <param name="TermMonths">The term, one of <see cref="CertificateProduct.TermsMonths"/>.</param>
/// <param name="CsrPem">The certificate signing request in PEM form. The host has parsed it and checked its key and names. Printed masked.</param>
/// <param name="CommonName">The common name of the CSR, lower case.</param>
/// <param name="Sans">The subject alternative names besides <paramref name="CommonName"/>, lower case, each once; empty for none.</param>
/// <param name="Dcv">The domain control validation the client chose.</param>
/// <param name="Organization">The organization for an organization or extended validation product, otherwise <see langword="null"/>.</param>
public sealed partial record CertificateOrderContext(
    PanelServerConnection Server,
    PanelService Service,
    string ServiceReference,
    PanelClientRef Client,
    string ProductId,
    int TermMonths,
    [property: SecretMember] string CsrPem,
    string CommonName,
    IReadOnlyList<string> Sans,
    CertificateDcvChoice Dcv,
    CertificateOrganizationContact? Organization);
