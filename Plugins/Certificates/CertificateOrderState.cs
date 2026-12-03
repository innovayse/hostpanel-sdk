using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>An order at the certificate authority and where it stands. A repeat of the call that placed it answers the same <see cref="ProvisioningRef"/>.</summary>
/// <param name="ProvisioningRef">The authority's reference of the order. Not empty. The host keeps it and sends it back in <see cref="Provisioning.PanelService.ProvisioningRef"/>.</param>
/// <param name="Status">Where the order stands. Never <see cref="CertificateStatus.Issued"/> unless the authority said so.</param>
/// <param name="ValidationSteps">The validation steps, empty when the authority reports none.</param>
public sealed record CertificateOrderState(string ProvisioningRef, CertificateStatus Status, IReadOnlyList<CertificateValidationStep> ValidationSteps)
{
    /// <summary>Gets the end of validity of the issued certificate when the authority reports it, otherwise <see langword="null"/>.</summary>
    public DateTimeOffset? NotAfter { get; init; }
}
