namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// An issued certificate as <see cref="IProvisioningCertificatePlugin.DownloadAsync"/> answers it: public material only. It
/// never holds a private key; the client generated the key with the CSR and keeps it.
/// </summary>
/// <param name="CertificatePem">The leaf certificate, one PEM <c>CERTIFICATE</c> block.</param>
/// <param name="ChainPem">The intermediate certificates as PEM <c>CERTIFICATE</c> blocks, from the issuer of the leaf upwards; empty when the authority sends none.</param>
/// <param name="SerialNumber">The serial number in upper case hexadecimal.</param>
/// <param name="NotBefore">The start of validity.</param>
/// <param name="NotAfter">The end of validity.</param>
public sealed record IssuedCertificate(string CertificatePem, string ChainPem, string SerialNumber, DateTimeOffset NotBefore, DateTimeOffset NotAfter);
