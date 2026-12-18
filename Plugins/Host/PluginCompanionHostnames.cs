namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>
/// The one rule that names the companion host of a service domain for a label, such as the private preview or the stage of
/// a site, so the host and a plugin always arrive at the same name. Under an ordinary domain the companion is a subdomain,
/// <c>label.domain</c> (<c>stage.example.com</c>). Under a shared zone, a zone the operator hands out one label of per
/// service (<c>sites.example.net</c>, with a wildcard DNS record and certificate for <c>*.sites.example.net</c>), a deeper
/// name would need DNS and a certificate the zone does not have, so the companion stays a sibling in the same zone:
/// <c>shop-stage.sites.example.net</c> for <c>shop.sites.example.net</c>.
/// </summary>
/// <remarks>
/// The shared zones are the operator's, never the plugin's: the host reports them in
/// <see cref="PluginHostingCapabilities.SharedZones"/>. A label is one DNS label (see
/// <see cref="Manifest.PluginFrameSubdomains.IsWellFormed"/>). Since 3.22.0.
/// </remarks>
public static class PluginCompanionHostnames
{
    /// <summary>The prefix of a site's conventional second name, dropped from a domain before a companion is named.</summary>
    private const string WwwPrefix = "www.";

    /// <summary>The longest DNS label.</summary>
    private const int MaxLabelLength = 63;

    /// <summary>The longest DNS name.</summary>
    private const int MaxNameLength = 253;

    /// <summary>Names the companion host of <paramref name="domain"/> for <paramref name="label"/>.</summary>
    /// <param name="domain">The service domain as stored; trimmed and lower-cased here, a leading <c>www.</c> is dropped.</param>
    /// <param name="label">The companion's label, such as <c>stage</c> or <c>preview</c>.</param>
    /// <param name="sharedZones">The operator's shared zones; empty when the host has none.</param>
    /// <returns>
    /// <c>first-label.zone</c> when the domain is exactly one label under a shared zone, otherwise <c>label.domain</c>; or
    /// <see langword="null"/> when the domain or the label is empty or the name would be longer than DNS allows.
    /// </returns>
    public static string? For(string? domain, string? label, IReadOnlyCollection<string> sharedZones)
    {
        ArgumentNullException.ThrowIfNull(sharedZones);

        var name = Normalize(domain);
        if (name.Length == 0 || !Manifest.PluginFrameSubdomains.IsWellFormed(label))
        {
            return null;
        }

        string companion;
        if (SharedZoneOf(name, sharedZones) is { } zone)
        {
            var first = name[..^(zone.Length + 1)];
            var sibling = $"{first}-{label}";
            if (sibling.Length > MaxLabelLength)
            {
                return null;
            }

            companion = $"{sibling}.{zone}";
        }
        else
        {
            companion = $"{label}.{name}";
        }

        return companion.Length <= MaxNameLength ? companion : null;
    }

    /// <summary>
    /// The shared zone <paramref name="domain"/> is exactly one label under, or <see langword="null"/> when it is under none.
    /// The longest matching zone wins, so <c>a.eu.sites.example.net</c> is under <c>eu.sites.example.net</c> when both are
    /// listed.
    /// </summary>
    /// <param name="domain">The service domain as stored.</param>
    /// <param name="sharedZones">The operator's shared zones.</param>
    /// <returns>The zone, lower case, or <see langword="null"/>.</returns>
    public static string? SharedZoneOf(string? domain, IReadOnlyCollection<string> sharedZones)
    {
        ArgumentNullException.ThrowIfNull(sharedZones);

        var name = Normalize(domain);
        string? best = null;
        foreach (var entry in sharedZones)
        {
            var zone = Normalize(entry);
            if (zone.Length == 0 || name.Length <= zone.Length + 1 || !name.EndsWith("." + zone, StringComparison.Ordinal))
            {
                continue;
            }

            var first = name[..^(zone.Length + 1)];
            if (!first.Contains('.', StringComparison.Ordinal) && (best is null || zone.Length > best.Length))
            {
                best = zone;
            }
        }

        return best;
    }

    /// <summary>Trims and lower-cases a name, drops a trailing dot and a leading <c>www.</c>.</summary>
    /// <param name="value">The name as written, or <see langword="null"/>.</param>
    /// <returns>The plain name; empty for none.</returns>
    private static string Normalize(string? value)
    {
        var name = (value ?? string.Empty).Trim().TrimEnd('.').ToLowerInvariant();
        return name.StartsWith(WwwPrefix, StringComparison.Ordinal) && name.Length > WwwPrefix.Length
            ? name[WwwPrefix.Length..]
            : name;
    }
}
