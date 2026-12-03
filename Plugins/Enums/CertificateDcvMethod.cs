namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>How control of a name is proven to the certificate authority (domain control validation). The values start at 1 and 0 is not valid. New values are only ever appended.</summary>
public enum CertificateDcvMethod
{
    /// <summary>An approval e-mail sent to an approver address of the domain.</summary>
    Email = 1,

    /// <summary>A file served over HTTP under <c>/.well-known/pki-validation/</c>.</summary>
    Http = 2,

    /// <summary>A CNAME record in the domain's DNS.</summary>
    Cname = 3,

    /// <summary>A TXT record in the domain's DNS holding the value the authority issued.</summary>
    DnsTxt = 4,
}
