using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.VirtualServers;
using static Hostpanel.Sdk.Tests.Support.ContractViolationAsserts;

namespace Hostpanel.Sdk.Tests.VirtualServers;

/// <summary>Tests of the endpoint form of a console session and of its contract check.</summary>
public sealed class VirtualServerConsoleEndpointTests
{
    private const string Password = "vnc-Secret-91";

    /// <summary>The endpoint is optional, the address form keeps its constructor, and the factory leaves the address empty.</summary>
    [Fact]
    public void Endpoint_IsOptional_AndFactoryBuildsEndpointForm()
    {
        var address = new VirtualServerConsole("https://console.example.test/s?t=abc", null);
        var endpoint = VirtualServerConsole.FromEndpoint(Vnc(), null);

        address.Endpoint.Should().BeNull();
        endpoint.Url.Should().BeEmpty();
        endpoint.Endpoint.Should().Be(Vnc());
        typeof(VirtualServerConsole).GetConstructors().Should().ContainSingle().Which.GetParameters().Should().HaveCount(2);
    }

    /// <summary>The console password never appears in the printed form of the endpoint or the console.</summary>
    [Fact]
    public void Endpoint_ToString_MasksPassword()
    {
        var console = VirtualServerConsole.FromEndpoint(Vnc(), null);

        Vnc().ToString().Should().NotContain(Password).And.Contain("Password = ***").And.Contain("Port = 5901");
        console.ToString().Should().NotContain(Password);
        VirtualServerContract.AssertHidesSecrets(console, Password);
    }

    /// <summary>Both forms, and both together, pass the shape check.</summary>
    [Fact]
    public void AssertConsoleIsWellFormed_ValidForms_Pass()
    {
        VirtualServerContract.AssertConsoleIsWellFormed(new VirtualServerConsole("wss://console.example.test/s", null));
        VirtualServerContract.AssertConsoleIsWellFormed(VirtualServerConsole.FromEndpoint(Vnc(), DateTimeOffset.UnixEpoch));
        VirtualServerContract.AssertConsoleIsWellFormed(VirtualServerConsole.FromEndpoint(Vnc() with { Password = null }, null));
        VirtualServerContract.AssertConsoleIsWellFormed(new VirtualServerConsole("https://console.example.test/s", null) { Endpoint = Vnc() });
    }

    /// <summary>A console with no form, a relative or odd address, or a malformed endpoint is rejected without echoing secrets.</summary>
    [Fact]
    public void AssertConsoleIsWellFormed_Malformed_Throws()
    {
        ViolationMessage(() => VirtualServerContract.AssertConsoleIsWellFormed(new VirtualServerConsole(string.Empty, null))).Should().Contain("neither an address nor an endpoint");
        ViolationMessage(() => VirtualServerContract.AssertConsoleIsWellFormed(new VirtualServerConsole("ftp://x.test/secret", null))).Should().NotContain("secret");
        ViolationMessage(() => VirtualServerContract.AssertConsoleIsWellFormed(VirtualServerConsole.FromEndpoint(Vnc() with { Protocol = VirtualServerConsoleProtocol.Unknown }, null))).Should().Contain("without a protocol");
        ViolationMessage(() => VirtualServerContract.AssertConsoleIsWellFormed(VirtualServerConsole.FromEndpoint(Vnc() with { Host = " " }, null))).Should().Contain("without a host");
        ViolationMessage(() => VirtualServerContract.AssertConsoleIsWellFormed(VirtualServerConsole.FromEndpoint(Vnc() with { Port = 0 }, null))).Should().NotContain(Password);
        ViolationMessage(() => VirtualServerContract.AssertConsoleIsWellFormed(VirtualServerConsole.FromEndpoint(Vnc() with { Port = 70000 }, null))).Should().Contain("port");
    }

    private static VirtualServerConsoleEndpoint Vnc()
    {
        return new VirtualServerConsoleEndpoint(VirtualServerConsoleProtocol.Vnc, "console.example.test", 5901, Password);
    }
}
