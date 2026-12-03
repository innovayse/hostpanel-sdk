using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>
/// A hosting control panel that can reinstall an account from its package: the account keeps its reference and its
/// package, and its contents are rebuilt as on a fresh create (for example a game server reinstalled from its template).
/// It extends <see cref="IProvisioningPanelPlugin"/>, which does not change, so a panel plugin built on an earlier version
/// loads and runs as before and has no reinstall. The host checks <c>plugin is IProvisioningPanelReinstallPlugin</c> at run
/// time and the manifest lists <see cref="PluginCapabilities.ProvisioningPanelReinstall"/>; for a plugin that does not
/// implement it the host answers <see cref="PanelOperationOutcome.NotSupported"/> without calling it.
/// </summary>
/// <remarks>
/// The rules of <see cref="IProvisioningPanelPlugin"/> hold here. A reinstall destroys the account's data, so the host asks
/// for it only on an explicit request, and a retry after a lost answer must not wipe the account twice: a plugin whose
/// panel can tell that a reinstall is still running answers <see cref="PanelOperationOutcome.Pending"/> (or
/// <c>Succeeded</c> once it is done) and starts no second run. An account the panel does not hold is <c>NotFound</c>, an
/// account the panel will not reinstall (for example a suspended one) is <c>Refused</c>, and the panel's text is never returned.
/// </remarks>
public interface IProvisioningPanelReinstallPlugin : IProvisioningPanelPlugin
{
    /// <summary>Reinstalls an account from its package, keeping the account.</summary>
    /// <param name="context">The server and the account; <see cref="PanelService.ProvisioningRef"/> is set.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>Pending</c> while the panel reinstalls in the background, <c>NotFound</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> ReinstallAccountAsync(PanelAccountContext context, CancellationToken ct);
}
