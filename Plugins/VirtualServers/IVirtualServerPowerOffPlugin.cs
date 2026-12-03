using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// A hard power off of a virtual server, as a separate opt in: a virtual server plugin implements it next to
/// <see cref="IVirtualServerPlugin"/> and lists <see cref="PluginCapabilities.VirtualServerPowerOff"/> in its manifest. A host
/// treats a plugin that does not implement it as <see cref="PanelOperationOutcome.NotSupported"/>. A plugin that implements it
/// makes <see cref="IVirtualServerPlugin.StopServerAsync"/> a graceful shutdown (the guest is asked to shut down) and this the
/// forced one (the power is cut), so the host can offer both.
/// </summary>
/// <remarks>
/// The rules of <see cref="IVirtualServerPlugin"/> hold here: the platform arrives with its stored credentials, a refusal and
/// a missing server are outcomes and never exceptions, a repeat ends in the same state as the first call, and the platform's
/// own text is never returned.
/// </remarks>
public interface IVirtualServerPowerOffPlugin : IVirtualServerPlugin
{
    /// <summary>Cuts the power of a server without asking the guest. Idempotent: a server that is already off is a success.</summary>
    /// <param name="context">The platform and the server.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>AlreadyApplied</c>, <c>Pending</c> while the platform applies it, <c>NotFound</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> PowerOffServerAsync(PanelAccountContext context, CancellationToken ct);
}
