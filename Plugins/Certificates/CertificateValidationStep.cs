using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// One validation step of an order: the proof the authority wants for one name, or an organization check. The instruction
/// members tell the client what to do; they are published in DNS or on the web anyway, so they are not secrets.
/// </summary>
/// <param name="Name">The name the step proves control of, or <see langword="null"/> for an organization step.</param>
/// <param name="Method">The method of a domain step, or <see langword="null"/> for an organization step.</param>
/// <param name="Status">Where the step stands.</param>
public sealed record CertificateValidationStep(string? Name, CertificateDcvMethod? Method, CertificateValidationStepStatus Status)
{
    /// <summary>Gets the address the approval e-mail went to, for <see cref="CertificateDcvMethod.Email"/>.</summary>
    public string? ApproverEmail { get; init; }

    /// <summary>Gets the full URL the file must be served at, for <see cref="CertificateDcvMethod.Http"/>.</summary>
    public string? HttpUrl { get; init; }

    /// <summary>Gets the content the file must have, for <see cref="CertificateDcvMethod.Http"/>.</summary>
    public string? HttpContent { get; init; }

    /// <summary>Gets the host name of the CNAME record, for <see cref="CertificateDcvMethod.Cname"/>.</summary>
    public string? CnameHost { get; init; }

    /// <summary>Gets the target of the CNAME record, for <see cref="CertificateDcvMethod.Cname"/>.</summary>
    public string? CnameTarget { get; init; }

    /// <summary>
    /// Gets the fully qualified name of the TXT record, for <see cref="CertificateDcvMethod.DnsTxt"/>: for example
    /// <c>_dnsauth.example.com</c>, or the validated name itself when the authority wants the record there.
    /// </summary>
    public string? TxtRecordName { get; init; }

    /// <summary>Gets the value the TXT record must hold, for <see cref="CertificateDcvMethod.DnsTxt"/>.</summary>
    public string? TxtRecordValue { get; init; }
}
