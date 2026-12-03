namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>Where one validation step of a certificate order stands. The values start at 1 and 0 is not valid. New values are only ever appended.</summary>
public enum CertificateValidationStepStatus
{
    /// <summary>The step waits for the client or the authority.</summary>
    Pending = 1,

    /// <summary>The step passed.</summary>
    Passed = 2,

    /// <summary>The step failed; the client may retry it, for example after fixing the DNS record.</summary>
    Failed = 3,
}
