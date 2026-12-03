namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// A place (a region, a data centre or a zone) a virtual server can be created in, as the platform lists it for the admin who
/// builds a product and for the client who orders one.
/// </summary>
/// <param name="Id">The location id exactly as the platform knows it; the host sends it back in <see cref="VirtualServerCreateContext.LocationId"/>. Not empty, and unique in one listing.</param>
/// <param name="Name">The display name, for example the city and the country the platform names. Not empty.</param>
/// <param name="CountryCode">The ISO 3166-1 alpha-2 country code in upper case, or <see langword="null"/> when the platform does not say.</param>
/// <param name="City">The city, or <see langword="null"/> when the platform does not say.</param>
/// <param name="AvailablePlans">
/// The names of the plans that can be created in this location, as <see cref="IVirtualServerPlugin.ListPlansAsync"/> returns them
/// in <see cref="VirtualServerPlan.Name"/>, or <see langword="null"/> when the platform does not say, in which case the host
/// treats every plan as available. An empty list means no plan can be created there now (for example while it is sold out).
/// </param>
public sealed record VirtualServerLocation(
    string Id,
    string Name,
    string? CountryCode,
    string? City,
    IReadOnlyList<string>? AvailablePlans);
