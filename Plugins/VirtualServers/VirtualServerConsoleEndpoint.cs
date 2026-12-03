using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// A console a client connects to with their own client (for example a VNC viewer) instead of opening an address: a host, a
/// port and, when the platform asks for one, a password. The password is a credential: the generated <c>ToString</c> prints
/// it masked, and neither the plugin nor the host logs it.
/// </summary>
/// <param name="Protocol">How the console is reached. Never <see cref="VirtualServerConsoleProtocol.Unknown"/>.</param>
/// <param name="Host">The host name or IP address to connect to. Not empty.</param>
/// <param name="Port">The TCP port to connect to, from 1 to 65535.</param>
/// <param name="Password">The password the console asks for, or <see langword="null"/> when it asks for none. Secret.</param>
public sealed partial record VirtualServerConsoleEndpoint(
    VirtualServerConsoleProtocol Protocol,
    string Host,
    int Port,
    [property: SecretMember] string? Password);
