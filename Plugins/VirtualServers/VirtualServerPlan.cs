namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>A size a virtual server can be created on or moved to, as the platform lists it for the admin who builds a product.</summary>
/// <param name="Name">The plan name exactly as the platform knows it; the host sends it back in <see cref="Provisioning.PanelPackage.Name"/>. Not empty, and unique in one listing. A platform whose plan names are not unique answers its stable plan id here and the name in <see cref="DisplayName"/>.</param>
/// <param name="CpuCores">The number of virtual processors, or <see langword="null"/> when the platform does not say.</param>
/// <param name="MemoryBytes">The memory in bytes, or <see langword="null"/> when the platform does not say.</param>
/// <param name="DiskBytes">The disk size in bytes, or <see langword="null"/> when the platform does not say.</param>
public sealed record VirtualServerPlan(string Name, int? CpuCores, long? MemoryBytes, long? DiskBytes)
{
    /// <summary>
    /// Gets the name to show people, when it differs from <see cref="Name"/>, or <see langword="null"/> to show
    /// <see cref="Name"/>. It need not be unique and the host never sends it back to the plugin. Optional and
    /// <see langword="null"/> by default, so existing plugins and hosts are unchanged.
    /// </summary>
    public string? DisplayName { get; init; }
}
