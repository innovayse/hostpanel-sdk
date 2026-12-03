using System.Globalization;
using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>
/// The values an operator saved for one server in the fields the plugin declares in
/// <see cref="PluginManifest.ServerSettings"/>, keyed by the setting's key and compared exactly. A setting the operator left
/// empty is absent. A value of a <see cref="Enums.PluginSettingType.Secret"/> setting arrives decrypted, so the whole set is
/// treated as secret: <see cref="ToString"/> prints only how many values there are, never a key's value, and a plugin must
/// never log a value, put one in a result or send it anywhere but its own panel.
/// </summary>
public sealed class PanelServerSettings
{
    /// <summary>The saved values by key.</summary>
    private readonly IReadOnlyDictionary<string, string> _values;

    /// <summary>Initializes a new instance of the <see cref="PanelServerSettings"/> class.</summary>
    /// <param name="values">The saved values by key; blank values are dropped, as a setting left empty is absent.</param>
    public PanelServerSettings(IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        _values = values
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
    }

    /// <summary>Gets the set with no values: the server has none saved, or the plugin declares no server settings.</summary>
    public static PanelServerSettings Empty { get; } = new(new Dictionary<string, string>());

    /// <summary>Gets the number of saved values.</summary>
    public int Count => _values.Count;

    /// <summary>Gets the keys that have a saved value.</summary>
    public IEnumerable<string> Keys => _values.Keys;

    /// <summary>Reads the saved text of a setting.</summary>
    /// <param name="key">The setting's key.</param>
    /// <returns>The value, or <see langword="null"/> when none is saved.</returns>
    public string? Get(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return _values.TryGetValue(key, out var value) ? value : null;
    }

    /// <summary>Reads a <see cref="Enums.PluginSettingType.Number"/> setting as a whole number.</summary>
    /// <param name="key">The setting's key.</param>
    /// <returns>The number, or <see langword="null"/> when none is saved or the saved text is not a whole number.</returns>
    public int? GetInt32(string key)
    {
        return int.TryParse(Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>Reads a <see cref="Enums.PluginSettingType.Boolean"/> setting.</summary>
    /// <param name="key">The setting's key.</param>
    /// <returns>The flag, or <see langword="null"/> when none is saved or the saved text is not <c>true</c> or <c>false</c>.</returns>
    public bool? GetBoolean(string key)
    {
        return bool.TryParse(Get(key), out var flag) ? flag : null;
    }

    /// <summary>Prints how many values the set holds and nothing of the values, because any of them may be a secret.</summary>
    /// <returns>The masked form.</returns>
    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"PanelServerSettings {{ Count = {_values.Count} }}");
    }
}
