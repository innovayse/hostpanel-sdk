using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>
/// The server a hosting panel or virtual server operation runs against: where it is and the credentials the host stores for it. The host
/// fills in what it has and a plugin reads the members its panel uses; a panel that authenticates with a user and a
/// token reads <see cref="Username"/> and <see cref="ApiToken"/>, one that uses a single key reads <see cref="AccessHash"/>, and one
/// that signs in with a user name and a password reads <see cref="Username"/> and <see cref="Password"/>.
/// <see cref="AccessHash"/>, <see cref="ApiToken"/> and <see cref="Password"/> are secrets: the generated <c>ToString</c> prints them masked,
/// and a plugin must never log them, put them in a result or send them anywhere but its own panel.
/// </summary>
/// <param name="ServerId">The host's id of the server, for the plugin's log lines.</param>
/// <param name="Name">The server's display name, for the plugin's log lines.</param>
/// <param name="Hostname">The host name the panel answers on.</param>
/// <param name="IpAddress">The server's primary address, or <see langword="null"/> when only the host name is known.</param>
/// <param name="Port">The port of the panel's API when the host has one saved. <see langword="null"/> means the plugin's own default port; the host never guesses one for the plugin.</param>
/// <param name="UseSsl"><see langword="true"/> when the panel's API is reached over HTTPS, <see langword="false"/> for plain HTTP; the server's saved setting, which the plugin honours when it builds the panel address.</param>
/// <param name="Username">The panel user the credentials belong to, or <see langword="null"/> when the panel has no such notion or none is saved.</param>
/// <param name="AccessHash">The panel's access key or hash, or <see langword="null"/> when none is saved. Secret.</param>
/// <param name="ApiToken">The panel's API token, or <see langword="null"/> when none is saved. Secret.</param>
/// <param name="AccountId">
/// The organisation, reseller or tenant id that scopes every API call of a panel that needs one next to the credentials,
/// or <see langword="null"/> when none is saved. The operator enters it in a field of the server form that the host shows
/// only for a plugin whose manifest sets <see cref="Manifest.PluginManifest.ServerAccountIdLabel"/>, with that label. It is
/// not a secret and prints in <c>ToString</c>. A plugin reads it from here and never asks the operator to join it to
/// <see cref="Username"/>. Optional and null by default, so existing callers and plugins are unchanged.
/// </param>
/// <param name="Password">
/// The panel user's password, or <see langword="null"/> when none is saved: a panel that authenticates with an access key
/// or a token has no password to keep. Secret. Optional and null by default, so existing callers and plugins are
/// unchanged. A host that does not fill it leaves it null, so a plugin that reads it sets <c>minHostVersion</c> to the first
/// host release that does.
/// </param>
public sealed partial record PanelServerConnection(
    int ServerId,
    string Name,
    string Hostname,
    string? IpAddress,
    int? Port,
    bool UseSsl,
    string? Username,
    [property: SecretMember] string? AccessHash,
    [property: SecretMember] string? ApiToken,
    string? AccountId = null,
    [property: SecretMember] string? Password = null)
{
    /// <summary>Backing field of <see cref="Settings"/>; empty unless the host passes some.</summary>
    private readonly PanelServerSettings _settings = PanelServerSettings.Empty;

    /// <summary>
    /// Gets the server's own host name when the operator saved a separate address for the panel's API, or
    /// <see langword="null"/> when the API answers on the server's host name. <see cref="Hostname"/> stays the address the
    /// API is dialled at, as it always was, so a plugin built on an earlier version reaches the panel unchanged; a plugin
    /// reads this one for an address it shows to a client, such as the account's own login page, which must be the
    /// server's public name and not an internal API address. Not a secret. Optional and null by default.
    /// </summary>
    public string? PublicHostname { get; init; }

    /// <summary>
    /// Gets the values the operator saved for this server in the fields the plugin declares in
    /// <see cref="Manifest.PluginManifest.ServerSettings"/>, for example a port or an API user. Never
    /// <see langword="null"/>: <see cref="PanelServerSettings.Empty"/> when there are none or the host is older than this
    /// member. Secret values arrive decrypted and print masked. A plugin that relies on it sets <c>minHostVersion</c> to the
    /// first host release that fills it.
    /// </summary>
    public PanelServerSettings Settings
    {
        get => _settings;
        init => _settings = value ?? PanelServerSettings.Empty;
    }
}
