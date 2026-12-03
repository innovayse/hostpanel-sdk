using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// A terminate that the platform may carry out later, as a separate opt in: a virtual server plugin implements it next to
/// <see cref="IVirtualServerPlugin"/> and lists <see cref="PluginCapabilities.VirtualServerScheduledTerminate"/> in its
/// manifest. It is for a platform that cannot delete a server at once but only cancels its contract, so the server is removed
/// at the end of the paid term. A host that knows this interface calls it instead of
/// <see cref="IVirtualServerPlugin.TerminateServerAsync"/>; an older host still calls the plain terminate, which the plugin
/// answers the same way without the date.
/// </summary>
/// <remarks>
/// The rules of <see cref="IVirtualServerPlugin"/> hold here. The plugin stops the server at once when the platform allows
/// it, so the client loses the service when the host terminates it, not when the platform removes it. The host counts the
/// service terminated when the answer is a success, records <see cref="VirtualServerTermination.RemovalScheduledAt"/> for the
/// admin, and never sends the terminate again for that service.
/// </remarks>
public interface IVirtualServerScheduledTerminatePlugin : IVirtualServerPlugin
{
    /// <summary>
    /// Terminates a server now or schedules its removal. Idempotent: a server whose removal is already scheduled answers
    /// <see cref="PanelOperationOutcome.AlreadyApplied"/> with the same date, and a server that is already gone answers
    /// <c>AlreadyApplied</c> with no date, never <c>NotFound</c>. When the platform refuses and nothing was scheduled, the answer
    /// is <c>Refused</c>.
    /// </summary>
    /// <param name="context">The platform, the server and the host's reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> or <c>AlreadyApplied</c> with the termination, or <c>Refused</c>.</returns>
    Task<ValueResult<VirtualServerTermination, PanelRefusalReason>> TerminateOrScheduleServerAsync(PanelTerminateContext context, CancellationToken ct);
}
