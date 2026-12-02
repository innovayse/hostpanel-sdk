namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>
/// Optional capability of the host API: reads the display names of catalogue products, so a plugin can show a product by
/// its name instead of its id. It extends <see cref="IPluginHostApi"/> and that interface does not change, so a plugin
/// checks with a type test (<c>host is IPluginHostCatalogApi catalog</c>) and falls back to the id when the host lacks it.
/// The interface is new, so the change is source and binary compatible. Since 3.18.0.
/// </summary>
/// <remarks>
/// It is a read and needs no <see cref="PluginHostAccess"/> kind. What a call may read depends on the panel it came
/// through, which the host decides and the plugin cannot choose:
/// <list type="bullet">
/// <item>An admin-area call reads every product, hidden or retired ones included, as an administrator sees them.</item>
/// <item>
/// A client-area call reads only what the caller could see in the portal: a product the catalogue offers (active, in an
/// active group), or the product of one of the call's client's services when the caller may view the client's services.
/// Any other product answers as if it did not exist, so a plugin cannot learn of a hidden product through a client call.
/// </item>
/// </list>
/// Products have one name; the host answers it as stored.
/// </remarks>
public interface IPluginHostCatalogApi : IPluginHostApi
{
    /// <summary>The most distinct product ids one call may ask for.</summary>
    const int MaxProductIds = 50;

    /// <summary>Reads the id and display name of the given products.</summary>
    /// <param name="productIds">
    /// The products, at most <see cref="MaxProductIds"/> distinct ids. A repeated id counts once; an id that is not
    /// positive, that does not exist or that the caller may not see is left out of the answer.
    /// </param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The products found, one per id, ordered by id; empty when none is found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="productIds"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="productIds"/> holds more than <see cref="MaxProductIds"/> distinct ids.</exception>
    Task<IReadOnlyList<PluginProduct>> GetProductsAsync(IReadOnlyCollection<int> productIds, CancellationToken ct);
}
