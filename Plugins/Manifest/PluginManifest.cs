using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Manifest;

/// <summary>
/// Deserialised representation of a plugin's <c>plugin.json</c> manifest file.
/// </summary>
public sealed class PluginManifest
{
    /// <summary>The longest <see cref="Changelog"/> a manifest may carry, in characters.</summary>
    public const int MaxChangelogLength = 4000;

    /// <summary>The longest <see cref="ServerAccountIdLabel"/>, in characters.</summary>
    public const int MaxServerAccountIdLabelLength = 60;

    /// <summary>Backing field of <see cref="Fields"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<PluginField> _fields = [];

    /// <summary>Backing field of <see cref="Capabilities"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<string> _capabilities = [];

    /// <summary>Backing field of <see cref="HostAccess"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<string> _hostAccess = [];

    /// <summary>Backing field of <see cref="ServerModules"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<string> _serverModules = [];

    /// <summary>Backing field of <see cref="Tags"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<string> _tags = [];

    /// <summary>Backing field of <see cref="Settings"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<PluginSetting> _settings = [];

    /// <summary>Backing field of <see cref="DomainFields"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<PluginDomainFieldSet> _domainFields = [];

    /// <summary>Backing field of <see cref="ServerSettings"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<PluginSetting> _serverSettings = [];

    /// <summary>Backing field of <see cref="Locales"/>; empty unless the manifest ships some.</summary>
    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _locales =
        new Dictionary<string, IReadOnlyDictionary<string, string>>();

    /// <summary>Backing field of <see cref="Api"/>; declares no routes unless the manifest does.</summary>
    private readonly PluginApi _api = new();

    /// <summary>Backing field of <see cref="Ui"/>; adds nothing unless the manifest does.</summary>
    private readonly PluginUi _ui = new();

    /// <summary>Backing field of <see cref="ExternalOrigins"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<string> _externalOrigins = [];

    /// <summary>Backing field of <see cref="FrameSubdomains"/>; empty unless the manifest lists some.</summary>
    private readonly IReadOnlyList<string> _frameSubdomains = [];

    /// <summary>
    /// Gets the version of the manifest format. An absent <c>manifestVersion</c> reads as <c>1</c>, the format
    /// that has only <see cref="Fields"/>; <c>2</c> adds <see cref="Settings"/>, <see cref="Locales"/>,
    /// <see cref="Api"/>, <see cref="Ui"/>, <see cref="ExternalOrigins"/> and <see cref="DomainFields"/>.
    /// </summary>
    public int ManifestVersion { get; init; } = 1;

    /// <summary>Gets the unique plugin identifier, the <c>id</c> field of <c>plugin.json</c>.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the human-readable display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the semver version string.</summary>
    public required string Version { get; init; }

    /// <summary>Gets the author name or organisation.</summary>
    public required string Author { get; init; }

    /// <summary>Gets a short description shown in the admin panel.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the plugin category type.</summary>
    public required PluginType Type { get; init; }

    /// <summary>Gets the display category label (e.g. "Hosting / Provisioning").</summary>
    public required string Category { get; init; }

    /// <summary>Gets the hex colour used for the plugin logo block.</summary>
    public string Color { get; init; } = "#6366f1";

    /// <summary>
    /// Gets the optional icon of the plugin: a path relative to the plugin package (forward slashes, for example
    /// <c>icon.svg</c> or <c>assets/icon.png</c>) to an SVG or PNG file. The host checks the file when the plugin is
    /// installed or loaded and shows it beside the plugin name; <see langword="null"/> (the default, and the value of
    /// a missing <c>icon</c>) shows the <see cref="Color"/> block with the plugin's initial instead.
    /// </summary>
    public string? Icon { get; init; }

    /// <summary>Gets the fully-qualified type name of the provider implementation.</summary>
    public required string EntryPoint { get; init; }

    /// <summary>Gets the SDK version this plugin was compiled against.</summary>
    public required string SdkVersion { get; init; }

    /// <summary>
    /// Gets the legacy list of configuration fields. Still read as written; <see cref="Settings"/>
    /// supersedes it, and <see cref="GetSettings"/> answers one list whichever of the two a manifest uses. A missing
    /// or <c>null</c> <c>fields</c> reads as an empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<PluginField> Fields
    {
        get => _fields;
        init => _fields = value ?? [];
    }

    /// <summary>
    /// Gets the typed settings an administrator fills in. A missing or <c>null</c> <c>settings</c> reads as an
    /// empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<PluginSetting> Settings
    {
        get => _settings;
        init => _settings = value ?? [];
    }

    /// <summary>
    /// Gets the extra domain fields a registrar plugin asks for, per group of zones (the <c>domainFields</c> field, manifest
    /// version 2). Only a <see cref="PluginType.Registrar"/> plugin declares any. <see cref="PluginDomainFieldRules.Match"/>
    /// answers the fields of one domain and <see cref="PluginDomainFieldRules.Validate"/> checks the values given for them. A
    /// missing or <c>null</c> <c>domainFields</c> reads as an empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<PluginDomainFieldSet> DomainFields
    {
        get => _domainFields;
        init => _domainFields = value ?? [];
    }

    /// <summary>
    /// Gets the texts of the plugin per locale: the locale code (for example <c>en</c>) to a map of text key to
    /// text. The keys are what <c>label</c> and <c>title</c> members refer to. A missing or <c>null</c>
    /// <c>locales</c> reads as an empty map, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Locales
    {
        get => _locales;
        init => _locales = value ?? new Dictionary<string, IReadOnlyDictionary<string, string>>();
    }

    /// <summary>Gets the routes the plugin answers. A missing or <c>null</c> <c>api</c> reads as no routes.</summary>
    public PluginApi Api
    {
        get => _api;
        init => _api = value ?? new PluginApi();
    }

    /// <summary>Gets the pages, menus and slot content the plugin adds. A missing or <c>null</c> <c>ui</c> reads as nothing added.</summary>
    public PluginUi Ui
    {
        get => _ui;
        init => _ui = value ?? new PluginUi();
    }

    /// <summary>
    /// Gets the web origins (scheme, host and port, for example <c>https://example.com</c>) the plugin's pages may
    /// load content from or link to. A missing or <c>null</c> <c>externalOrigins</c> reads as an empty list.
    /// </summary>
    public IReadOnlyList<string> ExternalOrigins
    {
        get => _externalOrigins;
        init => _externalOrigins = value ?? [];
    }

    /// <summary>
    /// Gets the host labels (the <c>frameSubdomains</c> field, for example <c>["preview"]</c>) under the reader's own service
    /// domains that the plugin's <c>preview</c> blocks may frame, beside the bare and <c>www</c> names the host frames anyway.
    /// For a label <c>preview</c> and a service on <c>example.com</c>, the host also allows <c>https://preview.example.com</c>.
    /// The domains are those of the reader's active services on products the operator bound to the plugin, never a domain the
    /// plugin names, so a label cannot reach another domain. Each entry is one DNS label (see <see cref="PluginFrameSubdomains"/>):
    /// lowercase letters, digits and inner hyphens, no dot and no wildcard, at most <see cref="PluginFrameSubdomains.MaxCount"/>
    /// of them. A missing or <c>null</c> <c>frameSubdomains</c> reads as an empty list. Since 3.21.0; a host built on an earlier
    /// version ignores the member, so a plugin that relies on it sets <c>minHostVersion</c> to the first host release that reads it.
    /// </summary>
    public IReadOnlyList<string> FrameSubdomains
    {
        get => _frameSubdomains;
        init => _frameSubdomains = value ?? [];
    }

    /// <summary>Gets a value indicating whether this plugin should appear in the Apps &amp; Integrations list.</summary>
    public bool ShowInIntegrations { get; init; }

    /// <summary>Gets the category name shown in the integrations grid (e.g. "Provisioning").</summary>
    public string? IntegrationsCategory { get; init; }

    /// <summary>
    /// Gets the optional capabilities the plugin declares, named in <see cref="PluginCapabilities"/> (for example
    /// <c>storedCredentials</c>). Lets the admin and the client portal show what a plugin can do without activating
    /// it; each entry must agree with the interfaces the plugin class implements. <c>storedCredentials</c> fits
    /// payment plugins (<see cref="PluginType.Payment"/>) only; <c>endpoints</c> and <c>tax</c> fit any plugin type. A type
    /// leaves the list empty when no capability applies to it. A missing or <c>null</c> <c>capabilities</c>
    /// in the JSON reads as an empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<string> Capabilities
    {
        get => _capabilities;
        init => _capabilities = value ?? [];
    }

    /// <summary>
    /// Gets the kinds of access to a client's hosting the plugin asks for, named in <see cref="Host.PluginHostAccess"/>
    /// (for example <c>ssh</c>); empty when it asks for none. A missing or <c>null</c> <c>hostAccess</c> in the JSON
    /// reads as an empty list. The admin plugins page shows each entry.
    /// </summary>
    public IReadOnlyList<string> HostAccess
    {
        get => _hostAccess;
        init => _hostAccess = value ?? [];
    }

    /// <summary>
    /// Gets the server module ids a provisioning plugin serves (the <c>serverModules</c> field, for example
    /// <c>["examplepanel"]</c>): the host sends a server whose module is listed here to this plugin. Required for a plugin
    /// that implements <see cref="Provisioning.IProvisioningPanelPlugin"/>, <see cref="VirtualServers.IVirtualServerPlugin"/> or
    /// <see cref="Licences.ILicenceProviderPlugin"/> (and so lists <see cref="PluginCapabilities.ProvisioningPanel"/>,
    /// <see cref="PluginCapabilities.VirtualServer"/> or <see cref="PluginCapabilities.Licence"/>), and ignored for every other plugin. Each id follows
    /// <see cref="PluginServerModules"/>, which also validates the list. A missing or <c>null</c> <c>serverModules</c>
    /// reads as an empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<string> ServerModules
    {
        get => _serverModules;
        init => _serverModules = value ?? [];
    }

    /// <summary>
    /// Gets the label of the account id field on the server form (the <c>serverAccountIdLabel</c> field, for example
    /// <c>"Reseller ID"</c>) of a provisioning plugin whose panel needs an organisation, reseller or tenant id next to
    /// the credentials. Setting it turns the field on: the host shows it for servers that use this plugin, with this
    /// label, and passes the value as <see cref="Provisioning.PanelServerConnection.AccountId"/>. It is a literal
    /// shown as it is, or a text key defined in the manifest's locales, like the other labels of a manifest; it is 1 to
    /// <see cref="MaxServerAccountIdLabelLength"/> characters with no control character. <see langword="null"/> when
    /// the manifest sets none, which keeps the field off and <c>AccountId</c> null.
    /// </summary>
    public string? ServerAccountIdLabel { get; init; }

    /// <summary>
    /// Gets the settings an operator fills in per server for a provisioning plugin (the <c>serverSettings</c> field, manifest
    /// version 2), for example the port of the panel's API or the API user. The host shows them on the server form of every
    /// server that uses this plugin, stores the values on the server record with the values of every
    /// <see cref="Enums.PluginSettingType.Secret"/> setting encrypted, and passes them in
    /// <see cref="Provisioning.PanelServerConnection.Settings"/>. Only a plugin that declares
    /// <see cref="PluginCapabilities.ProvisioningPanel"/> or <see cref="PluginCapabilities.VirtualServer"/> declares any, each
    /// key well formed (<see cref="PluginDomainFieldRules.IsValidKey(string?)"/>) and used once. A
    /// <see cref="PluginSetting.ConnectionRole"/> has no meaning here. A missing or <c>null</c> <c>serverSettings</c> reads as
    /// an empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<PluginSetting> ServerSettings
    {
        get => _serverSettings;
        init => _serverSettings = value ?? [];
    }

    /// <summary>
    /// Gets the SSH key agent profile a provisioning plugin names (the <c>agentProfile</c> field, for example
    /// <c>"hostingPanelV7"</c>): the host uses the profile to manage SSH keys on the servers that use this plugin, through the
    /// SSH key agent it keeps. It must be one of <see cref="PluginAgentProfiles.All"/>, matched exactly. It matters for a plugin
    /// that implements <see cref="Provisioning.IProvisioningPanelPlugin"/> and is ignored for every other plugin.
    /// <see langword="null"/> when the manifest sets none, which means the plugin's servers have no SSH key agent.
    /// </summary>
    [Obsolete("Superseded by SshAgentProfile: a plugin now ships its own profile instead of naming one the SDK defines. This member will be removed in 4.0.0.")]
    public string? AgentProfile { get; init; }

    /// <summary>
    /// Gets the id of the SSH key agent profile a provisioning plugin ships in its own package (the <c>sshAgentProfile</c>
    /// field, for example <c>"examplepanel"</c>): the host installs the profile file and the helpers the plugin carries
    /// under <see cref="PluginSshAgentLayout"/> and uses them to manage SSH keys on the servers that use this plugin. The id
    /// is checked by <see cref="PluginSshAgentLayout.IsValidProfileId(string?)"/>, and <see cref="PluginSshAgentLayout.ReservedProfile"/>
    /// is the host's own and cannot be named. It needs the <see cref="PluginCapabilities.ProvisioningPanel"/> capability.
    /// <see langword="null"/> when the manifest sets none, which means the plugin's servers have no SSH key agent profile.
    /// </summary>
    public string? SshAgentProfile { get; init; }

    /// <summary>
    /// Gets the plugin's tags (the <c>tags</c> field, for example <c>["backup", "billing"]</c>): short keywords that plugin
    /// registries use for discovery. Optional, and the host does nothing with them beyond reading and validating them. A tag
    /// is 2 to <see cref="PluginTags.MaxLength"/> lowercase letters, digits and hyphens with no leading <c>#</c>, and a
    /// manifest lists at most <see cref="PluginTags.MaxCount"/> of them (see <see cref="PluginTags"/>). A missing or
    /// <c>null</c> <c>tags</c> reads as an empty list, never <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<string> Tags
    {
        get => _tags;
        init => _tags = value ?? [];
    }

    /// <summary>
    /// Gets the lowest host version the plugin runs on (the <c>minHostVersion</c> field, for example <c>2.1.0</c>):
    /// a semantic version, <c>major.minor.patch</c> with an optional pre-release. <see langword="null"/> when the
    /// manifest sets none, which means no lower limit.
    /// </summary>
    public string? MinHostVersion { get; init; }

    /// <summary>
    /// Gets the highest host version the plugin runs on (the <c>maxHostVersion</c> field), in the same format as
    /// <see cref="MinHostVersion"/> and never below it. <see langword="null"/> when the manifest sets none, which means
    /// no upper limit.
    /// </summary>
    public string? MaxHostVersion { get; init; }

    /// <summary>
    /// Gets the version of the <c>Hostpanel.Sdk</c> package the plugin was built against (the <c>sdkPackageVersion</c>
    /// field, for example <c>3.13.0</c>): a semantic version. The build tooling the package ships writes it into the
    /// <c>plugin.json</c> that goes into the package, from the referenced package, so nobody keeps it in step by hand.
    /// <see langword="null"/> when the manifest states none. It is not <see cref="SdkVersion"/>,
    /// which names the manifest contract and stays <c>1.0</c>.
    /// </summary>
    public string? SdkPackageVersion { get; init; }

    /// <summary>
    /// Gets the notes for this plugin version (the <c>changelog</c> field), plain text of at most
    /// <see cref="MaxChangelogLength"/> characters. <see langword="null"/> when the manifest carries no notes.
    /// </summary>
    public string? Changelog { get; init; }

    /// <summary>
    /// Answers the settings of the plugin whichever format the manifest uses: <see cref="Settings"/> when it lists
    /// any, otherwise each legacy <see cref="Fields"/> entry converted with <see cref="PluginSetting.FromField"/>.
    /// </summary>
    /// <returns>The settings in declared order; empty when the manifest declares neither.</returns>
    public IReadOnlyList<PluginSetting> GetSettings()
    {
        return _settings.Count > 0 ? _settings : Fields.Select(PluginSetting.FromField).ToList();
    }
}
