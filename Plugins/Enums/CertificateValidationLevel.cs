namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>How much a certificate authority checks before it issues a certificate. The values start at 1 and 0 is not valid. New values are only ever appended.</summary>
public enum CertificateValidationLevel
{
    /// <summary>Domain validation: only control of each name is proven.</summary>
    Domain = 1,

    /// <summary>Organization validation: the organization in the certificate is checked as well.</summary>
    Organization = 2,

    /// <summary>Extended validation: the organization is checked under the extended validation guidelines.</summary>
    Extended = 3,
}
