namespace Hostpanel.Sdk.Plugins.Manifest;

/// <summary>
/// The rules for <see cref="PluginManifest.FrameSubdomains"/>, the host labels under the reader's own service domains a
/// plugin's <c>preview</c> block may frame. A label is one DNS label: 1 to <see cref="MaxLength"/> lowercase ASCII letters,
/// digits and hyphens that neither starts nor ends with a hyphen, so no dot, wildcard, port, scheme or upper case letter
/// fits. A manifest lists at most <see cref="MaxCount"/> of them.
/// </summary>
/// <remarks>
/// A label never names a domain by itself: the host joins it to the domains of the reader's own active services on products
/// bound to the plugin, the same domains the bare and <c>www</c> names come from. So a label widens what a plugin may frame
/// only to a name under a domain the reader already holds, never to another domain.
/// </remarks>
public static class PluginFrameSubdomains
{
    /// <summary>The most characters one label may have, the DNS limit of a label.</summary>
    public const int MaxLength = 63;

    /// <summary>The most labels a manifest may list.</summary>
    public const int MaxCount = 10;

    /// <summary>Tells whether one label is well formed; it does not look at the other labels of the list.</summary>
    /// <param name="label">The label to check.</param>
    /// <returns><see langword="true"/> when the label may appear in a <c>frameSubdomains</c> list.</returns>
    public static bool IsWellFormed(string? label)
    {
        if (string.IsNullOrEmpty(label) || label.Length > MaxLength || label[0] == '-' || label[^1] == '-')
        {
            return false;
        }

        foreach (var c in label)
        {
            var allowed = c is >= 'a' and <= 'z' || c is >= '0' and <= '9' || c == '-';
            if (!allowed)
            {
                return false;
            }
        }

        return true;
    }
}
