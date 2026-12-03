using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// A console session on a virtual server. Whoever opens the address controls the server, so it is a credential: the
/// generated <c>ToString</c> prints it masked, and neither the plugin nor the host logs it.
/// </summary>
/// <remarks>
/// A console comes in one of two forms. The address form sets <see cref="Url"/> and leaves <see cref="Endpoint"/>
/// <see langword="null"/>; that is the form every host understands. The endpoint form, for a platform that gives a host, a
/// port and a password instead of an address, sets <see cref="Endpoint"/> and leaves <see cref="Url"/> empty; a plugin that
/// answers it sets <c>minHostVersion</c> to the first host release that shows it. Both may be set when the platform offers
/// both. Build the endpoint form with <see cref="FromEndpoint"/>.
/// </remarks>
/// <param name="Url">The absolute, time limited address of the console (a VNC or web console), or empty when only <see cref="Endpoint"/> is set. Secret.</param>
/// <param name="ExpiresAt">When the address or the endpoint stops working, or <see langword="null"/> when the platform does not say.</param>
public sealed partial record VirtualServerConsole([property: SecretMember] string Url, DateTimeOffset? ExpiresAt)
{
    /// <summary>
    /// Gets the console to connect to with a client of the user's own, or <see langword="null"/> for the address form. Its
    /// password is a secret and is printed masked. Optional and <see langword="null"/> by default, so existing plugins and
    /// hosts are unchanged.
    /// </summary>
    public VirtualServerConsoleEndpoint? Endpoint { get; init; }

    /// <summary>Builds a console of the endpoint form, with no address.</summary>
    /// <param name="endpoint">The host, port and password to connect with.</param>
    /// <param name="expiresAt">When the endpoint stops working, or <see langword="null"/> when the platform does not say.</param>
    /// <returns>The console.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="endpoint"/> is <see langword="null"/>.</exception>
    public static VirtualServerConsole FromEndpoint(VirtualServerConsoleEndpoint endpoint, DateTimeOffset? expiresAt)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return new VirtualServerConsole(string.Empty, expiresAt) { Endpoint = endpoint };
    }
}
