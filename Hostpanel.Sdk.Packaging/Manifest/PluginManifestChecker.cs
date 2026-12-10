using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Hostpanel.Sdk.Packaging.Enums;
using Hostpanel.Sdk.Packaging.Naming;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Slots;

namespace Hostpanel.Sdk.Packaging.Manifest;

/// <summary>
/// The structural manifest rules that need no host state, written once so a host checking an upload and an author
/// checking a package before publishing run the same code. <see cref="Validate"/> checks the manifest alone and
/// <see cref="ValidateSdkReference(string, int)"/> the assemblies beside it. Rules that need the host (whether the entry point
/// implements a contract, whether a view file exists, whether a file name clashes with another installed plugin) stay
/// with the host.
/// </summary>
public static partial class PluginManifestChecker
{
    /// <summary>The locale whose texts must define every text key a manifest uses; the other locales may fall back to it.</summary>
    private const string EnglishLocale = "en";

    /// <summary>The file pattern of the assemblies read in a plugin folder.</summary>
    private const string AssemblyPattern = "*.dll";

    /// <summary>The longest icon name a menu may declare, in characters; checked beside <see cref="IconNamePattern"/>, which holds the shape only, so the number is written once.</summary>
    private const int MaxIconNameLength = 64;

    /// <summary>The name of the SDK assembly a plugin references, read from the assembly this package compiled against.</summary>
    private static readonly string SdkAssemblyName = typeof(PluginManifest).Assembly.GetName().Name!;

    /// <summary>The SDK major version of this package: the default for <see cref="ValidateSdkReference(string)"/>.</summary>
    private static readonly int SdkMajorVersion = typeof(PluginManifest).Assembly.GetName().Version!.Major;

    /// <summary>
    /// Matches a text key as the SDK documents it for <c>label</c> and <c>title</c> members: dot separated words
    /// such as <c>menu.reports</c>, with no spaces. Anything else is plain text that is shown as written. The end
    /// is <c>\z</c>, not <c>$</c>, because <c>$</c> also matches before a trailing newline.
    /// </summary>
    /// <returns>The compiled pattern.</returns>
    [GeneratedRegex(@"\A[A-Za-z][A-Za-z0-9_-]*(\.[A-Za-z0-9_-]+)+\z", RegexOptions.CultureInvariant, RegexLimits.TimeoutMilliseconds)]
    private static partial Regex TextKeyPattern();

    /// <summary>Matches a slot widget id: the shape <see cref="PluginSegment.Pattern"/> gives every literal segment (a page id, a route part), because the id is a key in a setting and a URL-safe reference.</summary>
    /// <returns>The compiled pattern.</returns>
    [GeneratedRegex(PluginSegment.Pattern, RegexOptions.CultureInvariant, RegexLimits.TimeoutMilliseconds)]
    private static partial Regex WidgetIdPattern();

    /// <summary>
    /// Matches the shape of a menu icon name: one or more lowercase letters, digits and hyphens, so a name
    /// can only select an icon the panel already ships, never point at a URL or carry markup. <c>\z</c>, not <c>$</c>,
    /// so a trailing newline is refused too.
    /// </summary>
    /// <returns>The compiled pattern.</returns>
    [GeneratedRegex(@"\A[a-z0-9-]+\z", RegexOptions.CultureInvariant, RegexLimits.TimeoutMilliseconds)]
    private static partial Regex IconNamePattern();

    /// <summary>
    /// Checks the manifest alone: its version, id, permissions, route paths, text keys and slots. A version 1 manifest
    /// declares none of the blocks these rules look at, so it passes by having nothing to break.
    /// </summary>
    /// <param name="manifest">The manifest, already read.</param>
    /// <param name="options">What the host decides: the manifest versions it reads and the client permission names it defines.</param>
    /// <returns>The first rule the manifest breaks, or <see langword="null"/> when it meets them all.</returns>
    public static PluginManifestViolation? Validate(PluginManifest manifest, PluginManifestOptions options)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(options);

        if (!options.SupportedManifestVersions.Contains(manifest.ManifestVersion))
        {
            return new PluginManifestViolation(
                PluginManifestRule.ManifestVersionUnknown,
                $"manifestVersion {manifest.ManifestVersion} is not one of {string.Join(", ", options.SupportedManifestVersions.Order())}");
        }

        if (!PluginIdentifier.IsValid(manifest.Id))
        {
            return new PluginManifestViolation(PluginManifestRule.PluginIdInvalid, "the manifest id is not a valid plugin id");
        }

        // The version decides upgrade, same and downgrade; a text that is not a strict version could slip past those
        // checks, so it is refused here.
        if (!PluginVersion.TryParse(manifest.Version, out _))
        {
            return new PluginManifestViolation(
                PluginManifestRule.VersionInvalid, "the manifest version is not a valid version: use major.minor.patch, for example 1.2.3");
        }

        return CheckRoutes(PluginArea.Client, manifest.Api.Client, options)
            ?? CheckRoutes(PluginArea.Admin, manifest.Api.Admin, options)
            ?? CheckCallbacks(manifest.Api, options)
            ?? CheckPages(PluginArea.Client, manifest.Ui.Client, options)
            ?? CheckPages(PluginArea.Admin, manifest.Ui.Admin, options)
            ?? CheckSlots(manifest.Ui.Slots, options)
            ?? CheckTags(manifest.Tags)
            ?? CheckFrameSubdomains(manifest.FrameSubdomains)
            ?? CheckHostVersions(manifest.MinHostVersion, manifest.MaxHostVersion)
            ?? CheckSdkPackageVersion(manifest.SdkPackageVersion, manifest.MinHostVersion)
            ?? CheckChangelog(manifest.Changelog)
            ?? CheckAccountIdLabel(manifest.ServerAccountIdLabel)
            ?? CheckAgentProfile(manifest)
            ?? CheckSshAgentProfile(manifest)
            ?? CheckConnectionRoles(manifest)
            ?? CheckDomainFields(manifest)
            ?? CheckServerSettings(manifest)
            ?? CheckTextKeys(manifest);
    }

    /// <summary>Checks the assemblies in a package folder against the major version of the SDK this package was built with.</summary>
    /// <param name="pluginDirectory">The folder holding the plugin's assemblies.</param>
    /// <returns>The violation naming the first outdated or unreadable assembly, or <see langword="null"/> when none is.</returns>
    public static PluginManifestViolation? ValidateSdkReference(string pluginDirectory)
    {
        return ValidateSdkReference(pluginDirectory, SdkMajorVersion);
    }

    /// <summary>
    /// Checks the assemblies in a plugin folder: one built against an older SDK major version than the host's is
    /// refused up front, because loading it would fail with a type load exception that names nothing useful. The
    /// assembly metadata is read without loading it, so the plugin never reaches the default load context.
    /// </summary>
    /// <param name="pluginDirectory">The folder holding the plugin's assemblies.</param>
    /// <param name="hostSdkMajorVersion">The SDK major version the host provides.</param>
    /// <returns>The violation naming the first outdated or unreadable assembly, or <see langword="null"/> when none is.</returns>
    public static PluginManifestViolation? ValidateSdkReference(string pluginDirectory, int hostSdkMajorVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pluginDirectory);

        string[] assemblyPaths;
        try
        {
            // Listed inside the try: a folder that is missing or cannot be listed is as much a refusal as a file that cannot be read.
            assemblyPaths = Directory.EnumerateFiles(pluginDirectory, AssemblyPattern, SearchOption.TopDirectoryOnly).ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new PluginManifestViolation(
                PluginManifestRule.AssemblyUnreadable, $"the plugin folder could not be listed ({ex.GetType().Name})");
        }

        foreach (var assemblyPath in assemblyPaths)
        {
            Version? referenced;
            try
            {
                referenced = ReadSdkReferenceVersion(assemblyPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // A file that cannot be read is a refusal of this plugin, not a fault of the request; only the exception type is kept.
                return new PluginManifestViolation(
                    PluginManifestRule.AssemblyUnreadable, $"{Path.GetFileName(assemblyPath)} could not be read ({ex.GetType().Name})");
            }

            if (referenced is not null && referenced.Major < hostSdkMajorVersion)
            {
                return new PluginManifestViolation(
                    PluginManifestRule.SdkAssemblyOutdated,
                    $"{Path.GetFileName(assemblyPath)} was built against SDK {referenced.Major}.{referenced.Minor}, "
                    + $"this host provides SDK {hostSdkMajorVersion}; rebuild the plugin against the current SDK");
            }
        }

        return null;
    }

    /// <summary>Gets the English texts of a manifest, the locale that must define every text key.</summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The texts by key, or <see langword="null"/> when the manifest ships no English locale.</returns>
    public static IReadOnlyDictionary<string, string>? EnglishTexts(PluginManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        return manifest.Locales
            .FirstOrDefault(pair => string.Equals(pair.Key, EnglishLocale, StringComparison.OrdinalIgnoreCase)).Value;
    }

    /// <summary>Tells whether a label value is shaped like a text key (dot separated words, no spaces) rather than plain text.</summary>
    /// <param name="value">The label value.</param>
    /// <returns><see langword="true"/> when the value has the shape of a text key.</returns>
    public static bool IsTextKey(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TextKeyPattern().IsMatch(value);
    }

    /// <summary>Checks that a value taken as a text key is defined in the English texts; the one rule manifest and view labels share.</summary>
    /// <param name="where">Where the value is written, for the log.</param>
    /// <param name="key">The text key.</param>
    /// <param name="english">The English texts, or <see langword="null"/> when there are none.</param>
    /// <returns>The violation, or <see langword="null"/> when the key is defined.</returns>
    public static PluginManifestViolation? CheckKeyDefined(string where, string key, IReadOnlyDictionary<string, string>? english)
    {
        return english is null || !english.ContainsKey(key)
            ? new PluginManifestViolation(
                PluginManifestRule.LabelKeyMissing, $"{where} uses the text key '{key}', which the '{EnglishLocale}' texts do not define")
            : null;
    }

    /// <summary>Reads the version of the SDK that a managed assembly references, from its metadata only.</summary>
    /// <param name="assemblyPath">The assembly file.</param>
    /// <returns>The referenced SDK version, or <see langword="null"/> when the file is not a managed assembly or does not reference the SDK.</returns>
    /// <exception cref="IOException">The file cannot be opened or read.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller may not read the file.</exception>
    private static Version? ReadSdkReferenceVersion(string assemblyPath)
    {
        try
        {
            using var stream = File.OpenRead(assemblyPath);
            using var peReader = new PEReader(stream);
            if (!peReader.HasMetadata)
            {
                return null;
            }

            var metadata = peReader.GetMetadataReader();
            foreach (var handle in metadata.AssemblyReferences)
            {
                var reference = metadata.GetAssemblyReference(handle);
                if (string.Equals(metadata.GetString(reference.Name), SdkAssemblyName, StringComparison.Ordinal))
                {
                    return reference.Version;
                }
            }

            return null;
        }
        catch (BadImageFormatException)
        {
            // A native library or a damaged file: it cannot have been built against the SDK, and loading it fails on its own terms.
            return null;
        }
    }

    /// <summary>Checks the routes one area declares: permission, path and uniqueness.</summary>
    /// <param name="area">The panel the routes belong to.</param>
    /// <param name="routes">The routes of the area.</param>
    /// <param name="options">What the host decides.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckRoutes(PluginArea area, IReadOnlyList<PluginRoute> routes, PluginManifestOptions options)
    {
        var seen = new HashSet<(PluginRouteMethod Method, string Template)>();
        foreach (var route in routes)
        {
            var where = $"api.{AreaMember(area)} {route.Method} '{route.Path}'";
            var violation = CheckPermission(area, route.Permission, where, options);
            if (violation is not null)
            {
                return violation;
            }

            if (!PluginRoutePath.TryNormalize(route.Path, out var template))
            {
                return PathViolation(where);
            }

            if (!seen.Add((route.Method, template)))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.RouteDuplicate, $"{where} is declared more than once in the {AreaMember(area)} area");
            }
        }

        return null;
    }

    /// <summary>
    /// Checks the callback routes: the SDK's own rule first (<see cref="PluginApi.CallbackProblems"/>: no permission, no
    /// streaming), then the path rule and uniqueness routes have.
    /// </summary>
    /// <param name="api">The manifest's <c>api</c> block.</param>
    /// <param name="options">What the host decides.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckCallbacks(PluginApi api, PluginManifestOptions options)
    {
        var problems = api.CallbackProblems();
        if (problems.Count > 0)
        {
            return new PluginManifestViolation(PluginManifestRule.CallbackInvalid, $"api.callbacks: {problems[0]}");
        }

        return CheckRoutes(PluginArea.Callback, api.Callbacks, options);
    }

    /// <summary>The violation for a path that breaks the path rule.</summary>
    /// <param name="where">Where the path is declared, for the log.</param>
    /// <returns>The <see cref="PluginManifestRule.RoutePathInvalid"/> violation.</returns>
    private static PluginManifestViolation PathViolation(string where)
    {
        return new PluginManifestViolation(
            PluginManifestRule.RoutePathInvalid,
            $"{where}: a path is lowercase segments and {{parameters}} below a leading slash, with no empty segment and no '..'");
    }

    /// <summary>
    /// Checks the pages of one area: the page id is a <see cref="PluginPageIdentifier"/> and unique in the area, a
    /// permission the area does not take or does not know, and the path rule of routes.
    /// </summary>
    /// <param name="area">The panel the pages belong to.</param>
    /// <param name="ui">The menus and pages of the area.</param>
    /// <param name="options">What the host decides.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckPages(PluginArea area, PluginUiArea ui, PluginManifestOptions options)
    {
        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var page in ui.Pages)
        {
            var where = $"ui.{AreaMember(area)}.pages '{page.Id}' path '{page.Path}'";

            // A page lookup answers not found for an id outside this rule, so a page accepted here must meet it or it is never reachable.
            if (!PluginPageIdentifier.IsValid(page.Id))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.PageIdInvalid,
                    $"{where}: a page id is 1 to {PluginPageIdentifier.MaxLength} lowercase letters, digits, hyphens and underscores, starting with a letter or digit");
            }

            // The lookup finds a page by area and id, so a second page with the same id in one area would be shadowed.
            if (!seenIds.Add(page.Id))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.PageIdInvalid, $"{where}: the page id is declared more than once in the {AreaMember(area)} area");
            }

            var violation = CheckPermission(area, page.Permission, where, options);
            if (violation is not null)
            {
                return violation;
            }

            // A page path sits below the plugin's own prefix like a route path does, so the same rule holds.
            if (!PluginRoutePath.TryNormalize(page.Path, out _))
            {
                return PathViolation(where);
            }
        }

        return CheckMenuIcons(area, ui.Menus);
    }

    /// <summary>
    /// Checks the icon each menu of one area names, when it names one. A panel looks the name up in its own icon set,
    /// so only a plain name is accepted: never a URL, markup or a path that a panel could be led to fetch or render.
    /// </summary>
    /// <param name="area">The panel the menus belong to.</param>
    /// <param name="menus">The menus of the area.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckMenuIcons(PluginArea area, IReadOnlyList<PluginMenuItem> menus)
    {
        foreach (var menu in menus)
        {
            if (menu.Icon is not null && (menu.Icon.Length > MaxIconNameLength || !IconNamePattern().IsMatch(menu.Icon)))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.MenuIconInvalid,
                    $"ui.{AreaMember(area)}.menus '{menu.Id}' icon: an icon is 1 to {MaxIconNameLength} lowercase letters, digits and hyphens");
            }
        }

        return null;
    }

    /// <summary>Checks the host version range: each bound, when set, is a semantic version, and the lower is not above the upper.</summary>
    /// <param name="min">The <c>minHostVersion</c>, or <see langword="null"/> for no lower limit.</param>
    /// <param name="max">The <c>maxHostVersion</c>, or <see langword="null"/> for no upper limit.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckHostVersions(string? min, string? max)
    {
        var invalid = ParseHostVersion(min, "minHostVersion", out var lower);
        if (invalid is not null)
        {
            return invalid;
        }

        invalid = ParseHostVersion(max, "maxHostVersion", out var upper);
        if (invalid is not null)
        {
            return invalid;
        }

        return lower is not null && upper is not null && lower.CompareTo(upper) > 0
            ? new PluginManifestViolation(PluginManifestRule.HostVersionRangeInverted, $"minHostVersion {min} is above maxHostVersion {max}")
            : null;
    }

    /// <summary>
    /// Checks the <c>sdkPackageVersion</c>: when set it is a semantic version, and the <c>minHostVersion</c> is not below the
    /// first host release that ships an SDK at least that new (<see cref="PluginSdkHostReleases"/>), because a lower bound
    /// would admit hosts the plugin's assembly cannot load on. An SDK no host release ships yet is refused too, because there
    /// is no host it can load on. The caller has already checked that <paramref name="minHostVersion"/>,
    /// when set, is a version.
    /// </summary>
    /// <param name="sdkPackageVersion">The <c>sdkPackageVersion</c>, or <see langword="null"/> when the manifest states none.</param>
    /// <param name="minHostVersion">The <c>minHostVersion</c>, or <see langword="null"/> for no lower limit.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckSdkPackageVersion(string? sdkPackageVersion, string? minHostVersion)
    {
        if (sdkPackageVersion is null)
        {
            return null;
        }

        if (!PluginVersion.TryParse(sdkPackageVersion, out var sdk))
        {
            return new PluginManifestViolation(
                PluginManifestRule.SdkPackageVersionInvalid, "sdkPackageVersion is not a valid version: use major.minor.patch, for example 3.13.0");
        }

        var firstHost = PluginSdkHostReleases.FirstHostShipping(sdk);
        if (firstHost is null)
        {
            return new PluginManifestViolation(
                PluginManifestRule.MinHostVersionBelowSdk,
                $"sdkPackageVersion {sdkPackageVersion} is newer than the SDK of every host release, so no host can load this plugin yet: build it on the SDK of a released host or wait for the host that ships it");
        }

        var belowFirstHost = !PluginVersion.TryParse(minHostVersion, out var min) || min.CompareTo(firstHost) < 0;
        return belowFirstHost
            ? new PluginManifestViolation(
                PluginManifestRule.MinHostVersionBelowSdk,
                $"minHostVersion {minHostVersion ?? "(none)"} is below {firstHost.Major}.{firstHost.Minor}.{firstHost.Patch}, the first host release that ships SDK {sdkPackageVersion}")
            : null;
    }

    /// <summary>Reads one bound of the host version range.</summary>
    /// <param name="text">The bound as written, or <see langword="null"/> for no limit.</param>
    /// <param name="member">The name of the manifest member, for the message.</param>
    /// <param name="version">The version, or <see langword="null"/> when the bound is not set or not valid.</param>
    /// <returns>The violation when the bound is set and is not a version, otherwise <see langword="null"/>.</returns>
    private static PluginManifestViolation? ParseHostVersion(string? text, string member, out PluginVersion? version)
    {
        version = null;
        if (text is null)
        {
            return null;
        }

        if (!PluginVersion.TryParse(text, out var parsed))
        {
            return new PluginManifestViolation(
                PluginManifestRule.HostVersionInvalid, $"{member} is not a valid version: use major.minor.patch, for example 1.2.3");
        }

        version = parsed;
        return null;
    }

    /// <summary>Checks the <c>changelog</c>: at most <see cref="PluginManifest.MaxChangelogLength"/> characters.</summary>
    /// <param name="changelog">The manifest's changelog, or <see langword="null"/> when it has none.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckChangelog(string? changelog)
    {
        if (changelog is not null && changelog.Length > PluginManifest.MaxChangelogLength)
        {
            return new PluginManifestViolation(
                PluginManifestRule.ChangelogTooLong, $"changelog: at most {PluginManifest.MaxChangelogLength} characters are allowed");
        }

        return null;
    }

    /// <summary>
    /// Checks the <c>serverAccountIdLabel</c>: when set, 1 to <see cref="PluginManifest.MaxServerAccountIdLabelLength"/>
    /// characters, not only white space and with no control character. Whether it is a literal or a text key is
    /// decided with the other texts, by <c>CheckTextKeys</c>.
    /// </summary>
    /// <param name="label">The manifest's account id label, or <see langword="null"/> when it has none.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckAccountIdLabel(string? label)
    {
        if (label is not null
            && (string.IsNullOrWhiteSpace(label)
                || label.Length > PluginManifest.MaxServerAccountIdLabelLength
                || label.Any(char.IsControl)))
        {
            return new PluginManifestViolation(
                PluginManifestRule.AccountIdLabelInvalid,
                $"serverAccountIdLabel: 1 to {PluginManifest.MaxServerAccountIdLabelLength} characters with no control character are allowed");
        }

        return null;
    }

    /// <summary>
    /// Checks the deprecated <c>agentProfile</c>: when set, it is one of the names the SDK still defines. The rule stays
    /// until the member is removed in 4.0.0, so a manifest written for an earlier SDK is judged as it always was.
    /// </summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckAgentProfile(PluginManifest manifest)
    {
#pragma warning disable CS0618 // The deprecated member and type are read on purpose: this is the check that keeps them honest.
        if (manifest.AgentProfile is not null && !PluginAgentProfiles.IsKnown(manifest.AgentProfile))
        {
            return new PluginManifestViolation(
                PluginManifestRule.AgentProfileInvalid,
                $"agentProfile: use one of {string.Join(", ", PluginAgentProfiles.All)}");
        }
#pragma warning restore CS0618

        return null;
    }

    /// <summary>
    /// Checks the <c>sshAgentProfile</c>: when set, it is a well formed profile id that is not the host's reserved one, and
    /// the plugin declares the <see cref="PluginCapabilities.ProvisioningPanel"/> capability, because the profile is for
    /// the servers of a panel plugin. The files the profile names are checked on the package, by <c>PluginAgentPackageChecker</c>.
    /// </summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckSshAgentProfile(PluginManifest manifest)
    {
        var profile = manifest.SshAgentProfile;
        if (profile is null)
        {
            return null;
        }

        if (!PluginSshAgentLayout.IsValidProfileId(profile)
            || string.Equals(profile, PluginSshAgentLayout.ReservedProfile, StringComparison.Ordinal))
        {
            return new PluginManifestViolation(
                PluginManifestRule.SshAgentProfileInvalid,
                $"sshAgentProfile: use lower case letters and digits joined by single hyphens, at most {PluginSshAgentLayout.MaxProfileIdLength} characters, and not {PluginSshAgentLayout.ReservedProfile}");
        }

        return manifest.Capabilities.Contains(PluginCapabilities.ProvisioningPanel, StringComparer.Ordinal)
            ? null
            : new PluginManifestViolation(
                PluginManifestRule.SshAgentProfileNotAllowed,
                $"sshAgentProfile: only a plugin that declares the {PluginCapabilities.ProvisioningPanel} capability may name one");
    }

    /// <summary>
    /// Checks the <c>connectionRole</c> of the settings: only a registrar plugin declares one, each role once, each on a
    /// setting of the type it needs, and a plugin that declares any declares at least the account name and the API key.
    /// </summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckConnectionRoles(PluginManifest manifest)
    {
        HashSet<RegistrarConnectionRole> seen = [];
        foreach (var setting in manifest.Settings)
        {
            if (setting.ConnectionRole is not { } role)
            {
                continue;
            }

            if (manifest.Type != PluginType.Registrar)
            {
                return new PluginManifestViolation(
                    PluginManifestRule.ConnectionRoleNotRegistrar,
                    $"settings '{setting.Key}' connectionRole: only a registrar plugin declares one");
            }

            if (!seen.Add(role))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.ConnectionRoleDuplicate,
                    $"settings '{setting.Key}' connectionRole: {role} is declared more than once");
            }

            if (RequiredSettingType(role) is { } required && setting.Type != required)
            {
                return new PluginManifestViolation(
                    PluginManifestRule.ConnectionRoleTypeMismatch,
                    $"settings '{setting.Key}' connectionRole: {role} needs a setting of type {required}");
            }
        }

        if (seen.Count > 0 && !(seen.Contains(RegistrarConnectionRole.AccountName) && seen.Contains(RegistrarConnectionRole.ApiKey)))
        {
            return new PluginManifestViolation(
                PluginManifestRule.ConnectionRolesIncomplete,
                $"settings: a registrar plugin that declares a connectionRole declares {RegistrarConnectionRole.AccountName} and {RegistrarConnectionRole.ApiKey}");
        }

        return null;
    }

    /// <summary>
    /// Checks the <c>serverSettings</c>: only a plugin that declares <see cref="PluginCapabilities.ProvisioningPanel"/> or
    /// <see cref="PluginCapabilities.VirtualServer"/> declares any, and each has a well formed key that no other server
    /// setting uses and no <c>connectionRole</c>, which only means something on a registrar's own settings.
    /// </summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckServerSettings(PluginManifest manifest)
    {
        if (manifest.ServerSettings.Count == 0)
        {
            return null;
        }

        if (!manifest.Capabilities.Contains(PluginCapabilities.ProvisioningPanel, StringComparer.Ordinal)
            && !manifest.Capabilities.Contains(PluginCapabilities.VirtualServer, StringComparer.Ordinal))
        {
            return new PluginManifestViolation(
                PluginManifestRule.ServerSettingsNotAllowed,
                $"serverSettings: only a plugin that declares the {PluginCapabilities.ProvisioningPanel} or the {PluginCapabilities.VirtualServer} capability declares them");
        }

        HashSet<string> keys = new(StringComparer.Ordinal);
        foreach (var setting in manifest.ServerSettings)
        {
            if (!PluginDomainFieldRules.IsValidKey(setting.Key) || !keys.Add(setting.Key) || setting.ConnectionRole is not null)
            {
                return new PluginManifestViolation(
                    PluginManifestRule.ServerSettingKeyInvalid,
                    $"serverSettings '{setting.Key}': use a well formed key that no other server setting uses, and no connectionRole");
            }
        }

        return null;
    }

    /// <summary>
    /// Checks the <c>domainFields</c>: only a registrar plugin declares any; each set names well formed zones and a valid
    /// operation list; no zone is named by two sets that apply to the same registrant and operation; and each field has a
    /// well formed key that its set does not use twice, options that fit its type, a valid bounded pattern and sane length bounds.
    /// </summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckDomainFields(PluginManifest manifest)
    {
        if (manifest.DomainFields.Count == 0)
        {
            return null;
        }

        if (manifest.Type != PluginType.Registrar)
        {
            return new PluginManifestViolation(
                PluginManifestRule.DomainFieldsNotRegistrar, "domainFields: only a registrar plugin declares them");
        }

        for (var index = 0; index < manifest.DomainFields.Count; index++)
        {
            var where = $"domainFields[{index}]";
            var violation = CheckDomainSet(manifest.DomainFields[index], where) ?? CheckDomainZoneOverlap(manifest.DomainFields, index, where);
            if (violation is not null)
            {
                return violation;
            }
        }

        return null;
    }

    /// <summary>Checks one set of domain fields on its own: zones, operations and every field.</summary>
    /// <param name="set">The set.</param>
    /// <param name="where">Where the set is declared, for the log.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckDomainSet(PluginDomainFieldSet set, string where)
    {
        if (set.Zones.Count == 0 || set.Zones.Any(zone => !PluginDomainFieldRules.IsValidZone(zone)))
        {
            return new PluginManifestViolation(
                PluginManifestRule.DomainZoneInvalid,
                $"{where} zones: list at least one zone of lower case letters, digits and hyphens in dot separated labels, with no leading dot (punycode for a unicode zone)");
        }

        if (set.Operations == PluginDomainOperations.None || (set.Operations & ~PluginDomainOperations.All) != 0)
        {
            return new PluginManifestViolation(
                PluginManifestRule.DomainOperationsInvalid, $"{where} operations: use register, transfer and contactChange");
        }

        var seenKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in set.Fields)
        {
            var fieldWhere = $"{where} fields '{field.Key}'";
            if (!PluginDomainFieldRules.IsValidKey(field.Key) || !seenKeys.Add(field.Key))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.DomainFieldKeyInvalid,
                    $"{fieldWhere}: a key is 1 to {PluginDomainField.MaxKeyLength} letters, digits, dots, underscores, colons and hyphens, starts with a letter or digit and is used once per set");
            }

            var violation = CheckDomainField(field, fieldWhere);
            if (violation is not null)
            {
                return violation;
            }
        }

        return null;
    }

    /// <summary>Checks one domain field: options, pattern and length bounds.</summary>
    /// <param name="field">The field.</param>
    /// <param name="where">Where the field is declared, for the log.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckDomainField(PluginDomainField field, string where)
    {
        var isSelect = field.Type == PluginDomainFieldType.Select;
        var optionsFit = isSelect
            ? field.Options.Count > 0
                && field.Options.All(option => !string.IsNullOrEmpty(option.Value))
                && field.Options.Select(option => option.Value).Distinct(StringComparer.Ordinal).Count() == field.Options.Count
            : field.Options.Count == 0;
        if (!optionsFit)
        {
            return new PluginManifestViolation(
                PluginManifestRule.DomainFieldOptionsInvalid,
                $"{where}: only a select field has options, and it lists at least one, each with a distinct non-empty value");
        }

        if (field.Pattern is not null && !IsUsablePattern(field.Pattern))
        {
            return new PluginManifestViolation(
                PluginManifestRule.DomainFieldPatternInvalid,
                $"{where} pattern: use a valid regular expression of at most {PluginDomainField.MaxPatternLength} characters");
        }

        var lengthsFit = field.MinLength is not < 0 && field.MaxLength is not < 0
            && (field.MinLength is not { } min || field.MaxLength is not { } max || min <= max);
        return lengthsFit
            ? null
            : new PluginManifestViolation(
                PluginManifestRule.DomainFieldLengthInvalid, $"{where}: minLength and maxLength are not negative and minLength is not above maxLength");
    }

    /// <summary>Tells whether a pattern builds under the length limit and the one time limit of this package.</summary>
    /// <param name="pattern">The pattern of a domain field.</param>
    /// <returns><see langword="true"/> when <see cref="PluginDomainFieldRules.CreatePattern"/> accepts it.</returns>
    private static bool IsUsablePattern(string pattern)
    {
        try
        {
            _ = PluginDomainFieldRules.CreatePattern(pattern, TimeSpan.FromMilliseconds(RegexLimits.TimeoutMilliseconds));
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>
    /// Checks that no earlier set names a zone of this set while applying to the same registrant and the same operation:
    /// that pair of sets would leave the winner undefined.
    /// </summary>
    /// <param name="sets">All sets of the manifest.</param>
    /// <param name="index">The position of the set being checked.</param>
    /// <param name="where">Where the set is declared, for the log.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckDomainZoneOverlap(IReadOnlyList<PluginDomainFieldSet> sets, int index, string where)
    {
        var set = sets[index];
        for (var earlier = 0; earlier < index; earlier++)
        {
            var other = sets[earlier];
            var sameHolder = set.Holder == PluginDomainHolder.Any || other.Holder == PluginDomainHolder.Any || set.Holder == other.Holder;
            var shared = set.Zones.Intersect(other.Zones, StringComparer.Ordinal).FirstOrDefault();
            if (sameHolder && (set.Operations & other.Operations) != 0 && shared is not null)
            {
                return new PluginManifestViolation(
                    PluginManifestRule.DomainZoneDuplicate,
                    $"{where} zones: '{shared}' is also named by domainFields[{earlier}] for the same registrant and operation");
            }
        }

        return null;
    }

    /// <summary>The setting type a connection role needs.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The one type the role is allowed on, or <see langword="null"/> when any type fits.</returns>
    private static PluginSettingType? RequiredSettingType(RegistrarConnectionRole role)
    {
        return role switch
        {
            RegistrarConnectionRole.ApiKey => PluginSettingType.Secret,
            RegistrarConnectionRole.ApiUrl => PluginSettingType.Url,
            RegistrarConnectionRole.TestMode => PluginSettingType.Boolean,
            _ => null,
        };
    }

    /// <summary>Checks the <c>tags</c> list: at most <see cref="PluginTags.MaxCount"/> tags, each well formed, none twice.</summary>
    /// <param name="tags">The manifest's tags.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckTags(IReadOnlyList<string> tags)
    {
        if (tags.Count > PluginTags.MaxCount)
        {
            return new PluginManifestViolation(PluginManifestRule.TagsInvalid, $"tags: at most {PluginTags.MaxCount} tags are allowed");
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var tag in tags)
        {
            if (!PluginTags.IsWellFormed(tag))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.TagsInvalid,
                    $"tags: a tag is {PluginTags.MinLength} to {PluginTags.MaxLength} lowercase letters, digits and hyphens, with no leading '#'");
            }

            if (!seen.Add(tag))
            {
                return new PluginManifestViolation(PluginManifestRule.TagsInvalid, $"tags: '{tag}' is listed more than once");
            }
        }

        return null;
    }

    /// <summary>
    /// Checks the <c>frameSubdomains</c> list: at most <see cref="PluginFrameSubdomains.MaxCount"/> labels, each one well
    /// formed DNS label, none twice. The host joins each label to the reader's own service domains, so a dot or a wildcard
    /// would let a label reach past the one name under such a domain it is meant to add.
    /// </summary>
    /// <param name="labels">The manifest's labels.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckFrameSubdomains(IReadOnlyList<string> labels)
    {
        if (labels.Count > PluginFrameSubdomains.MaxCount)
        {
            return new PluginManifestViolation(
                PluginManifestRule.FrameSubdomainsInvalid,
                $"frameSubdomains: at most {PluginFrameSubdomains.MaxCount} labels are allowed");
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var label in labels)
        {
            if (!PluginFrameSubdomains.IsWellFormed(label))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.FrameSubdomainsInvalid,
                    $"frameSubdomains: a label is 1 to {PluginFrameSubdomains.MaxLength} lowercase letters, digits and inner hyphens, with no dot or wildcard");
            }

            if (!seen.Add(label))
            {
                return new PluginManifestViolation(PluginManifestRule.FrameSubdomainsInvalid, $"frameSubdomains: '{label}' is listed more than once");
            }
        }

        return null;
    }

    /// <summary>Checks the slot entries: the widget id is safe and unique per slot, the slot exists, offers each context key, and its permission fits its area.</summary>
    /// <param name="slots">The slot entries.</param>
    /// <param name="options">What the host decides.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckSlots(IReadOnlyList<PluginSlotEntry> slots, PluginManifestOptions options)
    {
        var seen = new HashSet<(string Slot, string Id)>();
        foreach (var entry in slots)
        {
            var where = $"ui.slots '{entry.Id}'";
            if (entry.Id is null || !WidgetIdPattern().IsMatch(entry.Id))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.SlotWidgetIdInvalid, $"{where}: a widget id starts with a lowercase letter or digit and holds only lowercase letters, digits, hyphens and underscores");
            }

            if (!seen.Add((entry.Slot, entry.Id)))
            {
                return new PluginManifestViolation(
                    PluginManifestRule.SlotWidgetDuplicate, $"{where}: declared more than once for slot '{entry.Slot}'");
            }

            var slot = PluginSlots.Find(entry.Slot);
            if (slot is null)
            {
                return new PluginManifestViolation(PluginManifestRule.SlotUnknown, $"{where}: the host offers no slot '{entry.Slot}'");
            }

            var missing = entry.ContextKeys.FirstOrDefault(key => !slot.Offers(key));
            if (missing is not null)
            {
                return new PluginManifestViolation(
                    PluginManifestRule.SlotContextKeyNotOffered, $"{where}: slot '{slot.Id}' does not offer the context key '{missing}'");
            }

            var violation = CheckPermission(slot.Area, entry.Permission, where, options);
            if (violation is not null)
            {
                return violation;
            }
        }

        return null;
    }

    /// <summary>
    /// Checks a permission against the area it is declared in: an admin entry takes none, a client entry names
    /// <see cref="PluginPermissions.Any"/> or a client permission the host defines.
    /// </summary>
    /// <param name="area">The panel of the entry.</param>
    /// <param name="permission">The declared permission, or <see langword="null"/> for none.</param>
    /// <param name="where">Where the entry is declared, for the log.</param>
    /// <param name="options">What the host decides.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckPermission(PluginArea area, string? permission, string where, PluginManifestOptions options)
    {
        if (permission is null)
        {
            return null;
        }

        if (area == PluginArea.Admin)
        {
            return new PluginManifestViolation(
                PluginManifestRule.AdminPermissionDeclared, $"{where} declares permission '{permission}' and the admin area takes none");
        }

        if (permission == PluginPermissions.Any || options.ClientPermissionNames.Contains(permission))
        {
            return null;
        }

        return new PluginManifestViolation(
            PluginManifestRule.PermissionUnknown,
            $"{where} names permission '{permission}', which is neither '{PluginPermissions.Any}' nor a client permission");
    }

    /// <summary>
    /// Checks that every text key the menus, pages, settings and slots use is defined in the English texts. Two kinds
    /// of member are told apart. A menu or setting <c>label</c> and a page or slot <c>title</c> is a key when its value is
    /// shaped like one (see <see cref="IsTextKey"/>); any other value is plain text and needs no entry. A setting
    /// <c>description</c> and <c>placeholder</c> is usually literal help text or an example, which can have the shape of a
    /// key, so it counts as a key only when some locale defines that exact value; it must then be defined in English too.
    /// </summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The first violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? CheckTextKeys(PluginManifest manifest)
    {
        var english = EnglishTexts(manifest);

        foreach (var (where, value, isHelpText) in TextValues(manifest))
        {
            if (value is null)
            {
                continue;
            }

            var isKey = isHelpText
                ? manifest.Locales.Values.Any(texts => texts.ContainsKey(value))
                : IsTextKey(value);
            if (isKey)
            {
                var missing = CheckKeyDefined(where, value, english);
                if (missing is not null)
                {
                    return missing;
                }
            }
        }

        return null;
    }

    /// <summary>Lists every text member a manifest can fill with a key: menu labels, page and slot titles, setting texts.</summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>
    /// Each member's location for the log, its value (which may be <see langword="null"/>), and whether it is help text
    /// (a setting description or placeholder) that is a key only when a locale defines it.
    /// </returns>
    private static IEnumerable<(string Where, string? Value, bool IsHelpText)> TextValues(PluginManifest manifest)
    {
        (PluginArea Area, PluginUiArea Ui)[] areas = [(PluginArea.Client, manifest.Ui.Client), (PluginArea.Admin, manifest.Ui.Admin)];
        foreach (var (area, ui) in areas)
        {
            foreach (var menu in ui.Menus)
            {
                yield return ($"ui.{AreaMember(area)}.menus '{menu.Id}' label", menu.Label, false);
            }

            foreach (var page in ui.Pages)
            {
                yield return ($"ui.{AreaMember(area)}.pages '{page.Id}' title", page.Title, false);
            }
        }

        foreach (var entry in manifest.Ui.Slots)
        {
            yield return ($"ui.slots '{entry.Id}' title", entry.Title, false);
        }

        yield return ("serverAccountIdLabel", manifest.ServerAccountIdLabel, false);

        foreach (var setting in manifest.Settings)
        {
            yield return ($"settings '{setting.Key}' label", setting.Label, false);
            yield return ($"settings '{setting.Key}' description", setting.Description, true);
            yield return ($"settings '{setting.Key}' placeholder", setting.Placeholder, true);
        }

        foreach (var setting in manifest.ServerSettings)
        {
            yield return ($"serverSettings '{setting.Key}' label", setting.Label, false);
            yield return ($"serverSettings '{setting.Key}' description", setting.Description, true);
            yield return ($"serverSettings '{setting.Key}' placeholder", setting.Placeholder, true);
            foreach (var option in setting.Options)
            {
                yield return ($"serverSettings '{setting.Key}' option '{option.Value}' label", option.Label, false);
            }
        }

        foreach (var set in manifest.DomainFields)
        {
            foreach (var field in set.Fields)
            {
                yield return ($"domainFields '{field.Key}' label", field.Label, false);
                yield return ($"domainFields '{field.Key}' description", field.Description, true);
                yield return ($"domainFields '{field.Key}' placeholder", field.Placeholder, true);
                foreach (var option in field.Options)
                {
                    yield return ($"domainFields '{field.Key}' option '{option.Value}' label", option.Label, false);
                }
            }
        }
    }

    /// <summary>The name of an area's member in <c>api</c> and <c>ui</c>, as the manifest spells it.</summary>
    /// <param name="area">The panel.</param>
    /// <returns><c>client</c>, <c>admin</c> or <c>callbacks</c>.</returns>
    private static string AreaMember(PluginArea area)
    {
        return area switch
        {
            PluginArea.Admin => "admin",
            PluginArea.Callback => "callbacks",
            _ => "client",
        };
    }
}
