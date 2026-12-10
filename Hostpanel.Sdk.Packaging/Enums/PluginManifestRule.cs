namespace Hostpanel.Sdk.Packaging.Enums;

/// <summary>
/// A structural rule a plugin manifest breaks. Only rules that need no host state are here; a host adds its own
/// (view documents, whether an entry point implements a contract, ...) beside these. Values start at 1; 0 is not a
/// rule. A host maps by name, never by cast.
/// </summary>
public enum PluginManifestRule
{
    /// <summary>The manifest version is not one the validator was asked to accept.</summary>
    ManifestVersionUnknown = 1,

    /// <summary>The manifest id is not a valid plugin id.</summary>
    PluginIdInvalid = 2,

    /// <summary>The manifest version is not a strict semantic version.</summary>
    VersionInvalid = 3,

    /// <summary>A client route, page or slot permission is neither the any-permission marker nor a name the host defines.</summary>
    PermissionUnknown = 4,

    /// <summary>An admin route, page or slot declares a permission, which the admin area does not take.</summary>
    AdminPermissionDeclared = 5,

    /// <summary>A route or page path is not a slash followed by lowercase literal segments and parameters.</summary>
    RoutePathInvalid = 6,

    /// <summary>A method and path template is declared twice in one area.</summary>
    RouteDuplicate = 7,

    /// <summary>A callback route breaks the callback rules of the SDK (a permission, or streaming).</summary>
    CallbackInvalid = 8,

    /// <summary>A page id is not a valid page id, or is declared twice in one area.</summary>
    PageIdInvalid = 9,

    /// <summary>A menu icon is not a plain icon name.</summary>
    MenuIconInvalid = 10,

    /// <summary>A slot widget id is not a safe id.</summary>
    SlotWidgetIdInvalid = 11,

    /// <summary>A widget id is declared twice for one slot.</summary>
    SlotWidgetDuplicate = 12,

    /// <summary>A slot entry names a slot the SDK does not define.</summary>
    SlotUnknown = 13,

    /// <summary>A slot entry names a context key its slot does not offer.</summary>
    SlotContextKeyNotOffered = 14,

    /// <summary>A text key used by a label, title, description or placeholder is not defined in the English texts.</summary>
    LabelKeyMissing = 15,

    /// <summary>An assembly in the package was built against an older SDK major version than the host provides.</summary>
    SdkAssemblyOutdated = 16,

    /// <summary>An assembly in the package could not be read.</summary>
    AssemblyUnreadable = 17,

    /// <summary>The <c>tags</c> list has more tags than allowed, a tag that is not 2 to 30 lowercase letters, digits and hyphens, or the same tag twice.</summary>
    TagsInvalid = 18,

    /// <summary>The <c>minHostVersion</c> or <c>maxHostVersion</c> is not a valid semantic version.</summary>
    HostVersionInvalid = 19,

    /// <summary>The <c>minHostVersion</c> is above the <c>maxHostVersion</c>.</summary>
    HostVersionRangeInverted = 20,

    /// <summary>The <c>changelog</c> is longer than <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginManifest.MaxChangelogLength"/> characters.</summary>
    ChangelogTooLong = 21,

    /// <summary>
    /// The <c>serverAccountIdLabel</c> is empty or white space, is longer than
    /// <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginManifest.MaxServerAccountIdLabelLength"/> characters, or holds a
    /// control character.
    /// </summary>
    AccountIdLabelInvalid = 22,

    /// <summary>The <c>agentProfile</c> is not one of <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginAgentProfiles.All"/>.</summary>
    AgentProfileInvalid = 23,

    /// <summary>A setting declares a <c>connectionRole</c> in a plugin that is not a registrar plugin.</summary>
    ConnectionRoleNotRegistrar = 24,

    /// <summary>Two settings declare the same <c>connectionRole</c>.</summary>
    ConnectionRoleDuplicate = 25,

    /// <summary>A setting's type does not fit its <c>connectionRole</c>: <c>apiKey</c> needs a secret, <c>apiUrl</c> a url and <c>testMode</c> a boolean setting.</summary>
    ConnectionRoleTypeMismatch = 26,

    /// <summary>A registrar plugin declares a <c>connectionRole</c> but not both <c>accountName</c> and <c>apiKey</c>.</summary>
    ConnectionRolesIncomplete = 27,

    /// <summary>The <c>sdkPackageVersion</c> is not a valid semantic version.</summary>
    SdkPackageVersionInvalid = 28,

    /// <summary>
    /// The <c>minHostVersion</c> is missing or lower than the first host release that ships an SDK at least as new as the
    /// <c>sdkPackageVersion</c>, so the manifest admits a host the plugin cannot load on; or no host release ships an SDK that
    /// new yet, so there is no host to admit.
    /// </summary>
    MinHostVersionBelowSdk = 29,

    /// <summary>
    /// The <c>sshAgentProfile</c> is not a well formed profile id (see
    /// <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginSshAgentLayout.IsValidProfileId(string?)"/>) or is the reserved
    /// <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginSshAgentLayout.ReservedProfile"/>.
    /// </summary>
    SshAgentProfileInvalid = 30,

    /// <summary>The <c>sshAgentProfile</c> is set on a plugin that does not declare the <c>provisioningPanel</c> capability.</summary>
    SshAgentProfileNotAllowed = 31,

    /// <summary>A plugin that is not a registrar plugin declares <c>domainFields</c>.</summary>
    DomainFieldsNotRegistrar = 32,

    /// <summary>A domain field key is not well formed (see <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginDomainFieldRules.IsValidKey(string?)"/>) or two fields of one set share a key.</summary>
    DomainFieldKeyInvalid = 33,

    /// <summary>A set of domain fields names no zone, or a zone that is not well formed (see <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginDomainFieldRules.IsValidZone(string?)"/>).</summary>
    DomainZoneInvalid = 34,

    /// <summary>A zone is named by two sets that apply to the same registrant and the same operation, so the set that wins would be undefined.</summary>
    DomainZoneDuplicate = 35,

    /// <summary>A set of domain fields names no operation or a bit that is not an operation.</summary>
    DomainOperationsInvalid = 36,

    /// <summary>A domain field has options but is not a select field, or a select field has none or lists a value twice or one that is empty.</summary>
    DomainFieldOptionsInvalid = 37,

    /// <summary>A domain field pattern is not a valid regular expression, is longer than <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginDomainField.MaxPatternLength"/> characters or runs too long.</summary>
    DomainFieldPatternInvalid = 38,

    /// <summary>A domain field has a negative length bound or a minimum length above its maximum.</summary>
    DomainFieldLengthInvalid = 39,

    /// <summary>A plugin that declares neither the <c>provisioningPanel</c> nor the <c>virtualServer</c> capability declares <c>serverSettings</c>.</summary>
    ServerSettingsNotAllowed = 40,

    /// <summary>
    /// A server setting key is not well formed (see <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginDomainFieldRules.IsValidKey(string?)"/>),
    /// two server settings share a key, or a server setting names a <c>connectionRole</c>.
    /// </summary>
    ServerSettingKeyInvalid = 41,

    /// <summary>
    /// A <c>frameSubdomains</c> entry is not one well formed DNS label (see
    /// <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginFrameSubdomains.IsWellFormed(string?)"/>), is listed twice, or the list
    /// is longer than <see cref="Hostpanel.Sdk.Plugins.Manifest.PluginFrameSubdomains.MaxCount"/>.
    /// </summary>
    FrameSubdomainsInvalid = 42,
}
