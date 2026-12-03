using Hostpanel.Sdk.Packaging.Enums;
using Hostpanel.Sdk.Packaging.Manifest;
using Hostpanel.Sdk.Packaging.Tests.Support;

namespace Hostpanel.Sdk.Packaging.Tests.Manifest;

/// <summary>Tests of the <c>serverSettings</c> rules of <see cref="PluginManifestChecker"/>.</summary>
public sealed class PluginManifestCheckerServerSettingsTests
{
    /// <summary>The host's decisions the tests use: the default manifest versions and no client permission names.</summary>
    private static readonly PluginManifestOptions Options = new() { ClientPermissionNames = new HashSet<string>(StringComparer.Ordinal) };

    /// <summary>A valid port setting.</summary>
    private const string Port = "{\"key\":\"apiPort\",\"label\":\"API port\",\"type\":\"Number\",\"min\":1,\"max\":65535}";

    /// <summary>Checks a provisioning manifest with the given <c>serverSettings</c> and capabilities.</summary>
    /// <param name="serverSettings">The JSON array written in <c>serverSettings</c>.</param>
    /// <param name="capabilities">The JSON array written in <c>capabilities</c>.</param>
    /// <returns>The violation, or <see langword="null"/>.</returns>
    private static PluginManifestViolation? Check(string serverSettings, string capabilities = "[\"provisioningPanel\"]")
    {
        var members = "\"manifestVersion\":2,\"capabilities\":" + capabilities + ",\"serverSettings\":" + serverSettings;
        return PluginManifestChecker.Validate(ManifestJson.Read(members, "Provisioning"), Options);
    }

    /// <summary>A panel plugin and a virtual server plugin may declare server settings.</summary>
    /// <param name="capabilities">The capabilities.</param>
    [Theory]
    [InlineData("[\"provisioningPanel\"]")]
    [InlineData("[\"virtualServer\"]")]
    public void Validate_ServerSettingsOfAServerPlugin_Pass(string capabilities)
    {
        var violation = Check("[" + Port + ",{\"key\":\"apiUser\",\"label\":\"API user\",\"type\":\"Text\"}]", capabilities);

        violation?.Rule.Should().NotBe(PluginManifestRule.ServerSettingsNotAllowed).And.NotBe(PluginManifestRule.ServerSettingKeyInvalid);
    }

    /// <summary>A plugin that serves no server may not declare server settings.</summary>
    [Fact]
    public void Validate_ServerSettingsWithoutAServerCapability_Break()
    {
        Check("[" + Port + "]", "[]")!.Rule.Should().Be(PluginManifestRule.ServerSettingsNotAllowed);
    }

    /// <summary>A key that is not well formed, a key used twice and a connection role are refused.</summary>
    /// <param name="serverSettings">The JSON array written in <c>serverSettings</c>.</param>
    [Theory]
    [InlineData("[{\"key\":\"-port\",\"label\":\"Port\",\"type\":\"Number\"}]")]
    [InlineData("[" + Port + "," + Port + "]")]
    [InlineData("[{\"key\":\"apiKey\",\"label\":\"Key\",\"type\":\"Secret\",\"connectionRole\":\"ApiKey\"}]")]
    public void Validate_BadServerSettingKey_Breaks(string serverSettings)
    {
        Check(serverSettings)!.Rule.Should().Be(PluginManifestRule.ServerSettingKeyInvalid);
    }

    /// <summary>A manifest without server settings is not affected by the rules.</summary>
    [Fact]
    public void Validate_NoServerSettings_Pass()
    {
        Check("[]", "[]").Should().BeNull();
    }
}
