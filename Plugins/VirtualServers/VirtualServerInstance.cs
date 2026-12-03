using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// A virtual server the platform created. The reference is stable, so a retried create answers the same value.
/// <see cref="GeneratedPassword"/> is a secret: the generated <c>ToString</c> prints it masked, and neither the plugin nor
/// the host logs it.
/// </summary>
/// <param name="ProvisioningRef">The platform's reference for the server. Not empty. The host keeps it and sends it back in <see cref="Provisioning.PanelService.ProvisioningRef"/> on every later operation.</param>
/// <param name="IpAddress">The server's primary IPv4 address when the platform already knows it, otherwise <see langword="null"/>.</param>
/// <param name="Ipv6Address">The server's primary IPv6 address when the platform already knows it, otherwise <see langword="null"/>.</param>
/// <param name="GeneratedPassword">The root password the platform generated because it cannot set the requested one, or <see langword="null"/> when the requested password was applied or, with <see cref="SshKeyOnly"/>, when the server has no root password. Secret.</param>
public sealed partial record VirtualServerInstance(string ProvisioningRef, string? IpAddress, string? Ipv6Address, [property: SecretMember] string? GeneratedPassword)
{
    /// <summary>
    /// Gets whether the platform generated a root password on an earlier create that the host never received, so this answer
    /// cannot carry one. It is <see langword="true"/> only for a repeated create answered
    /// <see cref="Enums.PanelOperationOutcome.AlreadyApplied"/>, and then <see cref="GeneratedPassword"/> is <see langword="null"/>:
    /// the password is lost and the host offers a root password reset instead. Optional and <see langword="false"/> by default,
    /// so existing plugins and hosts are unchanged.
    /// </summary>
    public bool PasswordUnknown { get; init; }

    /// <summary>
    /// Gets whether the platform has no root password for this server at all: root logs in only with the SSH key the host sent
    /// in <see cref="VirtualServerCreateContext.SshPublicKey"/>, and the requested <see cref="VirtualServerCreateContext.RootPassword"/>
    /// was not applied. When it is <see langword="true"/>, <see cref="GeneratedPassword"/> is <see langword="null"/> and
    /// <see cref="PasswordUnknown"/> is <see langword="false"/>, and the host neither stores nor shows a root password for the
    /// server. A plugin that answers it declares <see cref="Manifest.PluginCapabilities.VirtualServerSshKeyRequired"/>, so the
    /// host always sends a key. Optional and <see langword="false"/> by default, so existing plugins and hosts are unchanged:
    /// a <see langword="null"/> <see cref="GeneratedPassword"/> still means the requested password was applied.
    /// </summary>
    public bool SshKeyOnly { get; init; }
}
