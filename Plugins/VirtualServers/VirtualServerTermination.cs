namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>The answer of <see cref="IVirtualServerScheduledTerminatePlugin.TerminateOrScheduleServerAsync"/>.</summary>
/// <param name="RemovalScheduledAt">
/// When the platform will remove the server and its disk, or <see langword="null"/> when it was removed already. A date in the
/// past is allowed for a repeat after the removal date passed and the platform still lists the server.
/// </param>
public sealed record VirtualServerTermination(DateTimeOffset? RemovalScheduledAt)
{
    /// <summary>Gets the answer for a server that is gone now.</summary>
    public static VirtualServerTermination Removed { get; } = new((DateTimeOffset?)null);
}
