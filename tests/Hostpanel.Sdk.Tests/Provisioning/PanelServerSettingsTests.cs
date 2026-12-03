using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Tests.Provisioning;

/// <summary>
/// Tests of the per-server settings, the public host name and the connection outcome added for panel plugins, and of the
/// answer of the account name rules.
/// </summary>
public sealed class PanelServerSettingsTests
{
    /// <summary>A connection built the old way has no settings and no public host name, and never a null settings set.</summary>
    [Fact]
    public void Connection_BuiltTheOldWay_HasEmptySettingsAndNoPublicHostname()
    {
        var connection = new PanelServerConnection(1, "web1", "api.web1.example", null, null, true, "root", null, "token");

        connection.Settings.Should().BeSameAs(PanelServerSettings.Empty);
        connection.PublicHostname.Should().BeNull();
        (connection with { Settings = null! }).Settings.Should().BeSameAs(PanelServerSettings.Empty);
    }

    /// <summary>The settings read typed values, and an empty or malformed value reads as absent.</summary>
    [Fact]
    public void Settings_ReadTypedValues()
    {
        var settings = new PanelServerSettings(new Dictionary<string, string>
        {
            ["apiPort"] = "2087",
            ["verify"] = "true",
            ["apiUser"] = "reseller",
            ["blank"] = " ",
            ["notANumber"] = "20x",
        });

        settings.GetInt32("apiPort").Should().Be(2087);
        settings.GetBoolean("verify").Should().BeTrue();
        settings.Get("apiUser").Should().Be("reseller");
        settings.Get("blank").Should().BeNull();
        settings.GetInt32("notANumber").Should().BeNull();
        settings.Get("missing").Should().BeNull();
        settings.Count.Should().Be(4);
    }

    /// <summary>The keys compare exactly.</summary>
    [Fact]
    public void Settings_KeysCompareExactly()
    {
        var settings = new PanelServerSettings(new Dictionary<string, string> { ["apiPort"] = "2087" });

        settings.Get("APIPORT").Should().BeNull();
    }

    /// <summary>No value is ever printed, on the set or on the connection that carries it, because any value may be a secret.</summary>
    [Fact]
    public void Settings_NeverPrintAValue()
    {
        var settings = new PanelServerSettings(new Dictionary<string, string> { ["apiSecret"] = "top-secret-value" });
        var connection = new PanelServerConnection(1, "web1", "web1.example", null, null, true, "root", null, null) { Settings = settings };

        settings.ToString().Should().Be("PanelServerSettings { Count = 1 }");
        connection.ToString().Should().NotContain("top-secret-value").And.Contain("Settings = PanelServerSettings { Count = 1 }");
    }

    /// <summary>The public host name is not a secret and prints.</summary>
    [Fact]
    public void Connection_PrintsThePublicHostname()
    {
        var connection = new PanelServerConnection(1, "web1", "10.0.0.5", null, null, true, "root", null, null) { PublicHostname = "web1.example" };

        connection.ToString().Should().Contain("PublicHostname = web1.example");
    }

    /// <summary>A failed test may answer the new missing credentials outcome, and its value is stable.</summary>
    [Fact]
    public void ConnectionTest_CredentialsMissing_IsAFailure()
    {
        var result = PanelConnectionTestResult.Failed(PanelConnectionOutcome.CredentialsMissing);

        result.Outcome.Should().Be(PanelConnectionOutcome.CredentialsMissing);
        result.Version.Should().BeNull();
        ((int)PanelConnectionOutcome.CredentialsMissing).Should().Be(5);
    }

    /// <summary>The accepting answer accepts both names.</summary>
    [Fact]
    public void AccountNamesCheck_Accepted_AcceptsBoth()
    {
        PanelAccountNamesCheck.Accepted.Should().Be(new PanelAccountNamesCheck(true, true));
    }
}
