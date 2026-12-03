using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Results;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// The catalogue of the locations a platform can create a server in, as a separate opt in: a virtual server plugin implements
/// it next to <see cref="IVirtualServerPlugin"/> and lists <see cref="PluginCapabilities.VirtualServerLocations"/> in its
/// manifest. A host treats a plugin that does not implement it as <see cref="PanelOperationOutcome.NotSupported"/> and keeps
/// the location to the plugin's own settings. It is a separate interface because a new operation always arrives as a new
/// interface, never as a member of an existing one.
/// </summary>
/// <remarks>
/// The location the host chose reaches <see cref="IVirtualServerPlugin.CreateServerAsync"/> in
/// <see cref="VirtualServerCreateContext.LocationId"/>. A plugin that receives an id it does not list refuses the create with
/// <see cref="PanelRefusalReason.Other"/>, and one that receives no id falls back to its own default.
/// </remarks>
public interface IVirtualServerLocationPlugin : IVirtualServerPlugin
{
    /// <summary>
    /// Lists the locations the platform can create a server in, with the plans each one offers when the platform says. Read
    /// only; safe to repeat. A location the platform lists but cannot create servers in for this account is left out.
    /// </summary>
    /// <param name="context">The platform.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with every location once (an empty list when there is none), <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<ValueResult<IReadOnlyList<VirtualServerLocation>, PanelRefusalReason>> ListLocationsAsync(VirtualServerCatalogContext context, CancellationToken ct);
}
