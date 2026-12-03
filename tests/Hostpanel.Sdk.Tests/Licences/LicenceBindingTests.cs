using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Licences;
using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Tests.Licences;

/// <summary>Tests of <see cref="LicenceBinding.TryParse"/>, the address rule the host and every licence plugin share.</summary>
public sealed class LicenceBindingTests
{
    /// <summary>A public address is accepted in its canonical form.</summary>
    /// <param name="text">The typed address.</param>
    /// <param name="expected">The normalised value.</param>
    [Theory]
    [InlineData("8.8.8.8", "8.8.8.8")]
    [InlineData("  1.1.1.1 ", "1.1.1.1")]
    [InlineData("2606:4700:4700::1111", "2606:4700:4700::1111")]
    [InlineData("::ffff:8.8.4.4", "8.8.4.4")]
    public void TryParse_PublicAddress_IsIpBinding(string text, string expected)
    {
        LicenceBinding.TryParse(text, out var binding).Should().BeTrue();

        binding!.Kind.Should().Be(LicenceBindingKind.IpAddress);
        binding.Value.Should().Be(expected);
    }

    /// <summary>Loopback, private, shared, documentation, multicast and malformed addresses are refused.</summary>
    /// <param name="text">The typed address.</param>
    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("10.1.2.3")]
    [InlineData("172.16.0.1")]
    [InlineData("192.168.1.1")]
    [InlineData("100.64.0.1")]
    [InlineData("169.254.1.1")]
    [InlineData("192.0.2.10")]
    [InlineData("203.0.113.5")]
    [InlineData("224.0.0.1")]
    [InlineData("0.0.0.0")]
    [InlineData("255.255.255.255")]
    [InlineData("::1")]
    [InlineData("fe80::1")]
    [InlineData("fd00::1")]
    [InlineData("2001:db8::1")]
    [InlineData("1")]
    [InlineData("1.2.3")]
    [InlineData("999.1.1.1")]
    public void TryParse_NonPublicOrMalformedAddress_IsRefused(string text)
    {
        LicenceBinding.TryParse(text, out var binding).Should().BeFalse();
        binding.Should().BeNull();
    }

    /// <summary>A fully qualified host name is accepted in lower case without a trailing dot, and an internationalised one in ASCII.</summary>
    /// <param name="text">The typed host name.</param>
    /// <param name="expected">The normalised value.</param>
    [Theory]
    [InlineData("Server1.Example.COM", "server1.example.com")]
    [InlineData("host.example.com.", "host.example.com")]
    [InlineData("bücher.example", "xn--bcher-kva.example")]
    public void TryParse_Hostname_IsHostnameBinding(string text, string expected)
    {
        LicenceBinding.TryParse(text, out var binding).Should().BeTrue();

        binding!.Kind.Should().Be(LicenceBindingKind.Hostname);
        binding.Value.Should().Be(expected);
    }

    /// <summary>Empty text, single labels, bad labels and numeric top level labels are refused.</summary>
    /// <param name="text">The typed text.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("localhost")]
    [InlineData("-bad.example.com")]
    [InlineData("bad-.example.com")]
    [InlineData("under_score.example.com")]
    [InlineData("a..example.com")]
    [InlineData("host.123")]
    [InlineData("http://example.com")]
    public void TryParse_InvalidHostname_IsRefused(string? text)
    {
        LicenceBinding.TryParse(text, out _).Should().BeFalse();
    }

    /// <summary>A host name longer than the limit is refused.</summary>
    [Fact]
    public void TryParse_TooLongHostname_IsRefused()
    {
        var label = new string('a', 60);
        var text = string.Join('.', label, label, label, label, label) + ".com";

        LicenceBinding.TryParse(text, out _).Should().BeFalse();
    }

    /// <summary>The capability name and the appended refusal reasons keep their wire values.</summary>
    [Fact]
    public void Names_AreStable()
    {
        PluginCapabilities.Licence.Should().Be("licence");
        ((int)PanelRefusalReason.AddressInvalid).Should().Be(15);
        ((int)PanelRefusalReason.AddressTaken).Should().Be(16);
    }

    /// <summary>The licence key is printed masked.</summary>
    [Fact]
    public void LicenceDetails_ToString_HidesKey()
    {
        LicenceBinding.TryParse("8.8.8.8", out var binding).Should().BeTrue();
        var details = new LicenceDetails("lic-1", "p1", binding!, LicenceStatus.Active) { LicenceKey = "key-secret-77" };

        details.ToString().Should().NotContain("key-secret-77");
    }
}
