namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// Why a hosting panel, a virtual server platform, a certificate authority or a licence vendor refused an operation, in the host's terms. The host turns the value
/// into a sentence in the caller's language, so a plugin never returns the other side's text, a user name or a domain to
/// describe a refusal. The values start at 1 and 0 is not valid. New values are only ever appended.
/// </summary>
public enum PanelRefusalReason
{
    /// <summary>The package name is not one the panel knows. For a virtual server platform it is the plan name.</summary>
    PackageUnknown = 1,

    /// <summary>The user name is not acceptable to the panel (too long, reserved or badly formed).</summary>
    UsernameInvalid = 2,

    /// <summary>The domain is not acceptable to the panel, or it is already hosted there under another account.</summary>
    DomainInvalid = 3,

    /// <summary>The panel's password policy rejected the password.</summary>
    PasswordRejected = 4,

    /// <summary>The panel or the reseller is at a limit, for example the account count or the disk quota.</summary>
    LimitReached = 5,

    /// <summary>The credentials in the server connection are valid but not allowed to do this.</summary>
    AccessDenied = 6,

    /// <summary>The panel refused for a reason none of the other values describes.</summary>
    Other = 7,

    /// <summary>The image a virtual server is created or rebuilt from is not one the platform knows.</summary>
    ImageUnknown = 8,

    /// <summary>The name of a virtual server is not acceptable to the platform (too long, reserved or badly formed), or a different server already holds it. A retried create of our own name is not a refusal: it is <see cref="PanelOperationOutcome.AlreadyApplied"/>.</summary>
    NameInvalid = 9,

    /// <summary>The certificate signing request is not acceptable to the certificate authority (it does not parse, its key is too weak, or its names do not match the order).</summary>
    CsrInvalid = 10,

    /// <summary>The certificate authority does not allow the chosen domain control validation method, or the approver address, for this product or name.</summary>
    DcvMethodNotAllowed = 11,

    /// <summary>The certificate product id or term is not one the certificate authority sells.</summary>
    ProductUnknown = 12,

    /// <summary>The certificate authority finished validation and it failed, so the operation cannot go on.</summary>
    ValidationFailed = 13,

    /// <summary>The certificate is not issued yet, so it cannot be downloaded, reissued or revoked.</summary>
    NotIssuedYet = 14,

    /// <summary>The IP address or host name a licence is to be bound to is not one the licence vendor accepts (badly formed, private, reserved, or of a kind the product does not take).</summary>
    AddressInvalid = 15,

    /// <summary>The IP address or host name already holds a licence of the product that is not this service's licence, for example one bought from another partner. A retried issue that finds this service's own licence is not a refusal: it is <see cref="PanelOperationOutcome.AlreadyApplied"/>.</summary>
    AddressTaken = 16,
}
