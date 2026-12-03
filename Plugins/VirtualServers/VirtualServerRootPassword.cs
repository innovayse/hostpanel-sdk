using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// What a rebuild or a root password reset answers. A platform that applied the password the host sent has nothing to add,
/// and one that can only generate a password answers it here. <see cref="GeneratedPassword"/> is a secret: the generated
/// <c>ToString</c> prints it masked.
/// </summary>
/// <param name="GeneratedPassword">The root password the platform generated, or <see langword="null"/> when the requested password was applied or, with <see cref="SshKeyOnly"/>, when the server has no root password. Secret.</param>
public sealed partial record VirtualServerRootPassword([property: SecretMember] string? GeneratedPassword)
{
    /// <summary>
    /// Gets whether the rebuilt server has no root password at all: root logs in only with the SSH key the host sent in
    /// <see cref="VirtualServerRebuildContext.SshPublicKey"/>, and the requested password was not applied. When it is
    /// <see langword="true"/>, <see cref="GeneratedPassword"/> is <see langword="null"/>, and the host drops any root password
    /// it kept for the server and neither stores nor shows one, as for <see cref="VirtualServerInstance.SshKeyOnly"/>. A plugin
    /// that answers it declares <see cref="Manifest.PluginCapabilities.VirtualServerSshKeyRequired"/>. Optional and
    /// <see langword="false"/> by default, so existing plugins and hosts are unchanged: a <see langword="null"/>
    /// <see cref="GeneratedPassword"/> still means the requested password was applied. Since 3.19.0.
    /// </summary>
    public bool SshKeyOnly { get; init; }
}
