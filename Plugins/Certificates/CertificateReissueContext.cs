using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>Input for <see cref="IProvisioningCertificatePlugin.ReissueAsync"/>: a new key and names for an order within its validity. The CSR prints masked and is never logged.</summary>
/// <param name="Server">The certificate authority account.</param>
/// <param name="Service">The service; <see cref="PanelService.ProvisioningRef"/> is the order's reference.</param>
/// <param name="CsrPem">The new certificate signing request in PEM form, checked by the host. Printed masked.</param>
/// <param name="CommonName">The common name of the CSR, lower case.</param>
/// <param name="Sans">The subject alternative names besides the common name, lower case, each once.</param>
/// <param name="Dcv">The domain control validation for the names.</param>
public sealed partial record CertificateReissueContext(
    PanelServerConnection Server,
    PanelService Service,
    [property: SecretMember] string CsrPem,
    string CommonName,
    IReadOnlyList<string> Sans,
    CertificateDcvChoice Dcv);
