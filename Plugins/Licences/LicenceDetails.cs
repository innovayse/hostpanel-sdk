using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>
/// A licence the vendor holds, as an issue, a rebind or a read answers it. <see cref="LicenceKey"/> is a secret: the
/// generated <c>ToString</c> prints it masked, and neither the plugin nor the host logs it.
/// </summary>
/// <param name="ProvisioningRef">The vendor's reference for the licence. Not empty. The host keeps it and sends it back in <see cref="Provisioning.PanelService.ProvisioningRef"/> on every later operation. A rebind may answer a new one when the vendor moves a licence by replacing it.</param>
/// <param name="ProductId">The vendor's id of the licensed product. Not empty.</param>
/// <param name="Binding">The address the licence is bound to.</param>
/// <param name="Status">The licence's state.</param>
public sealed partial record LicenceDetails(string ProvisioningRef, string ProductId, LicenceBinding Binding, LicenceStatus Status)
{
    /// <summary>Gets the date the licence's current term ends, when the vendor reports one; otherwise <see langword="null"/>.</summary>
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>Gets the licence key the client enters in the licensed software, for a vendor that issues one; otherwise <see langword="null"/>. Secret.</summary>
    [SecretMember]
    public string? LicenceKey { get; init; }
}
