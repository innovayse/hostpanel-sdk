namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// Where a certificate order stands at the certificate authority. The values start at 1 and 0 is not valid. New values are
/// only ever appended. Only <see cref="Issued"/> means a certificate can be downloaded; a plugin that cannot tell answers
/// <see cref="Pending"/> or throws, and never guesses <see cref="Issued"/>.
/// </summary>
public enum CertificateStatus
{
    /// <summary>The order is placed but validation has not started, for example while it waits for payment or review at the authority.</summary>
    Pending = 1,

    /// <summary>Domain control or organization validation is running; see the validation steps.</summary>
    Validating = 2,

    /// <summary>The certificate is issued and can be downloaded.</summary>
    Issued = 3,

    /// <summary>The authority rejected the order; it will not be issued.</summary>
    Rejected = 4,

    /// <summary>The certificate was revoked.</summary>
    Revoked = 5,

    /// <summary>The certificate is past its validity.</summary>
    Expired = 6,

    /// <summary>The order was cancelled before issuance.</summary>
    Cancelled = 7,
}
