using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// Input for <see cref="IVirtualServerPlugin.CreateServerAsync"/>. The host chooses <see cref="Name"/> and stores it before it
/// calls the plugin, so a retry of the same create sends the same name: that is what makes the call idempotent.
/// <see cref="RootPassword"/> is a secret and is printed masked.
/// </summary>
/// <param name="Server">The platform to create the virtual server on.</param>
/// <param name="Service">The service the virtual server is for; <see cref="PanelService.ProvisioningRef"/> is <see langword="null"/>.</param>
/// <param name="Client">The client the virtual server is for. Required; the e-mail address and the name inside it are optional because the host may not have them.</param>
/// <param name="Plan">The plan to size the server by; <see cref="PanelPackage.Name"/> is a name <see cref="IVirtualServerPlugin.ListPlansAsync"/> returned.</param>
/// <param name="ImageId">The id of the image to install, as <see cref="IVirtualServerPlugin.ListImagesAsync"/> returned it in <see cref="VirtualServerImage.Id"/>.</param>
/// <param name="Name">The name of the virtual server on the platform, also used as its host name. Stable across retries of one create, and unique on the platform.</param>
/// <param name="RootPassword">The initial password of the root or administrator user. Secret. A platform that cannot set it generates one and answers it in <see cref="VirtualServerInstance.GeneratedPassword"/>; a platform that gives root no password ignores it and answers <see cref="VirtualServerInstance.SshKeyOnly"/>.</param>
/// <param name="SshPublicKey">A public key to authorize for the root user, or <see langword="null"/> for none. Never <see langword="null"/> for a plugin that declares <see cref="Manifest.PluginCapabilities.VirtualServerSshKeyRequired"/>.</param>
public sealed partial record VirtualServerCreateContext(
    PanelServerConnection Server,
    PanelService Service,
    PanelClientRef Client,
    PanelPackage Plan,
    string ImageId,
    string Name,
    [property: SecretMember] string RootPassword,
    string? SshPublicKey)
{
    /// <summary>
    /// Gets the per product choices the host stores next to the plan, keyed by the names the plugin documents (for example a
    /// region, backups or an IPv6 address), or <see langword="null"/> when the product has none. Never a secret. A plugin
    /// ignores a key it does not know and refuses a value it does not accept with <see cref="Enums.PanelRefusalReason.Other"/>.
    /// Optional and null by default, so existing plugins and hosts are unchanged.
    /// </summary>
    public IReadOnlyDictionary<string, string>? ProductOptions { get; init; }

    /// <summary>
    /// Gets the id of the location to create the server in, as <see cref="IVirtualServerLocationPlugin.ListLocationsAsync"/>
    /// returned it in <see cref="VirtualServerLocation.Id"/>, or <see langword="null"/> when the host did not choose one; the
    /// plugin then uses its own default. Optional and null by default, so existing plugins and hosts are unchanged.
    /// </summary>
    public string? LocationId { get; init; }
}
