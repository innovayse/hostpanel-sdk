namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>How a <see cref="VirtualServers.VirtualServerConsoleEndpoint"/> is reached. Since 3.19.0; in this namespace since 3.20.1.</summary>
public enum VirtualServerConsoleProtocol
{
    /// <summary>Not set. Never a valid answer; it is the default so a missing value is caught.</summary>
    Unknown = 0,

    /// <summary>A VNC (RFB) server.</summary>
    Vnc = 1,

    /// <summary>A serial console reached over a raw TCP or telnet connection.</summary>
    Serial = 2,

    /// <summary>A web console reached over HTTPS at the host and port.</summary>
    Web = 3,
}
