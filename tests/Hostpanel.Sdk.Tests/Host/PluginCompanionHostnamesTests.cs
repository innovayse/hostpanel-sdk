using Hostpanel.Sdk.Plugins.Host;

namespace Hostpanel.Sdk.Tests.Host;

/// <summary>Pins <see cref="PluginCompanionHostnames"/>: the companion of a domain under an ordinary domain and under a shared zone.</summary>
public sealed class PluginCompanionHostnamesTests
{
    /// <summary>The shared zones the cases use.</summary>
    private static readonly string[] Zones = ["sites.example.net", "eu.sites.example.net"];

    /// <summary>A domain one label under a shared zone gets a sibling; any other domain gets a subdomain.</summary>
    /// <param name="domain">The service domain.</param>
    /// <param name="label">The companion label.</param>
    /// <param name="expected">The companion host, or null.</param>
    [Theory]
    [InlineData("shop.sites.example.net", "stage", "shop-stage.sites.example.net")]
    [InlineData("SHOP.Sites.Example.Net.", "stage", "shop-stage.sites.example.net")]
    [InlineData("www.shop.sites.example.net", "stage", "shop-stage.sites.example.net")]
    [InlineData("a.eu.sites.example.net", "stage", "a-stage.eu.sites.example.net")]
    [InlineData("a.b.sites.example.net", "stage", "stage.a.b.sites.example.net")]
    [InlineData("sites.example.net", "stage", "stage.sites.example.net")]
    [InlineData("example.com", "stage", "stage.example.com")]
    [InlineData("www.example.com", "preview", "preview.example.com")]
    [InlineData("notsites.example.net", "stage", "stage.notsites.example.net")]
    [InlineData("example.com", "Stage", null)]
    [InlineData("example.com", "", null)]
    [InlineData("", "stage", null)]
    [InlineData(null, "stage", null)]
    public void For_NamesTheCompanion(string? domain, string label, string? expected)
    {
        PluginCompanionHostnames.For(domain, label, Zones).Should().Be(expected);
    }

    /// <summary>Without shared zones every companion is a subdomain.</summary>
    [Fact]
    public void For_NoSharedZones_IsASubdomain()
    {
        PluginCompanionHostnames.For("shop.sites.example.net", "stage", []).Should().Be("stage.shop.sites.example.net");
    }

    /// <summary>A sibling label longer than DNS allows has no companion.</summary>
    [Fact]
    public void For_SiblingLabelTooLong_ReturnsNull()
    {
        var first = new string('a', 60);

        PluginCompanionHostnames.For($"{first}.sites.example.net", "stage", Zones).Should().BeNull();
    }

    /// <summary>The longest zone the domain is one label under is the one found.</summary>
    [Fact]
    public void SharedZoneOf_PrefersTheLongestZone()
    {
        PluginCompanionHostnames.SharedZoneOf("a.eu.sites.example.net", Zones).Should().Be("eu.sites.example.net");
        PluginCompanionHostnames.SharedZoneOf("a.sites.example.net", Zones).Should().Be("sites.example.net");
        PluginCompanionHostnames.SharedZoneOf("example.com", Zones).Should().BeNull();
    }

    /// <summary>The capabilities keep the shared zones they were built with.</summary>
    [Fact]
    public void Capabilities_KeepTheirSharedZones()
    {
        var capabilities = new PluginHostingCapabilities(true, true, true, ["8.3"], ["sites.example.net"]);

        capabilities.SharedZones.Should().Equal("sites.example.net");
    }
}
