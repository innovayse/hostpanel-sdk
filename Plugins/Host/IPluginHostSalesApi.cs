namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>
/// Optional capability of the host API: sells one-off products the plugin owns, such as packs of credits, through the
/// host's own checkout and invoices. It extends <see cref="IPluginHostApi"/>, which does not change, so a plugin checks
/// with a type test (<c>call.Host is IPluginHostSalesApi sales</c>). Since 3.24.0.
/// </summary>
/// <remarks>
/// <para>
/// Every member needs <see cref="PluginHostAccess.Sales"/> in the manifest's <c>hostAccess</c>. An admin-area call reads
/// and writes the plugin's offers; a client-area call only reads what that client can buy. A plugin reaches the offers it
/// saved and no other product of the catalogue.
/// </para>
/// <para>
/// A saved offer is an ordinary catalogue product of the digital type with the SKU <c>{pluginId}:{key}</c>, sold once:
/// it is never renewed and no account is provisioned for it. The host stores SKUs in upper case, so a plugin compares
/// <see cref="Fulfilment.FulfilmentLine.Sku"/> with its own SKU ignoring case. What a paid offer delivers is told to the
/// plugin like any digital line, so it must declare <see cref="Manifest.PluginCapabilities.Fulfilment"/> (or be a
/// fulfilment plugin) and implement <see cref="Fulfilment.IFulfilmentPlugin"/>: without that no offer is saved or sold.
/// </para>
/// </remarks>
public interface IPluginHostSalesApi : IPluginHostApi
{
    /// <summary>The longest offer key; the key and the plugin id together must also fit the host's SKU length of 64.</summary>
    const int MaxKeyLength = 32;

    /// <summary>The longest offer name.</summary>
    const int MaxNameLength = 200;

    /// <summary>The longest offer description.</summary>
    const int MaxDescriptionLength = 1000;

    /// <summary>The most UTF-8 bytes of an offer's metadata.</summary>
    const int MaxMetadataBytes = 16 * 1024;

    /// <summary>The most offers one plugin may have, removed ones not counted.</summary>
    const int MaxOffers = 100;

    /// <summary>The highest price an offer may have.</summary>
    const decimal MaxPrice = 1_000_000_000m;

    /// <summary>
    /// Lists the plugin's offers, ordered by price and then key. On an admin-area call: every offer that was not removed,
    /// inactive ones included, priced in the installation's base currency. On a client-area call: only the offers the
    /// caller's client can buy now, priced in the currency that client pays in, as the catalogue prices them; empty for a
    /// caller who may not place orders.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The offers.</returns>
    /// <exception cref="PluginHostAccessException">The plugin does not declare <see cref="PluginHostAccess.Sales"/>.</exception>
    Task<IReadOnlyList<PluginOffer>> ListOffersAsync(CancellationToken ct);

    /// <summary>Creates the offer with the specification's key, or updates it; a removed key is offered again. Admin-area calls only.</summary>
    /// <param name="spec">What to sell and for how much.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The offer as saved, priced in the installation's base currency.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="spec"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginHostAccessException">
    /// The host refused: <see cref="Enums.PluginHostAccessFailure.NotAllowed"/> off the admin area, without the
    /// <see cref="PluginHostAccess.Sales"/> kind or without fulfilment, <see cref="Enums.PluginHostAccessFailure.InvalidRequest"/> for a
    /// specification that breaks a rule of <see cref="PluginOfferSpec"/>,
    /// <see cref="Enums.PluginHostAccessFailure.Conflict"/> when another product holds the SKU,
    /// <see cref="Enums.PluginHostAccessFailure.LimitReached"/> at <see cref="MaxOffers"/> or the installation's product cap.
    /// </exception>
    Task<PluginOffer> SaveOfferAsync(PluginOfferSpec spec, CancellationToken ct);

    /// <summary>
    /// Removes the offer: its product is retired, never deleted, so past orders and invoices keep it. Removing a removed
    /// offer again does nothing. Admin-area calls only.
    /// </summary>
    /// <param name="key">The offer's key.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes once the offer is no longer sold.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginHostAccessException">
    /// The host refused: <see cref="Enums.PluginHostAccessFailure.NotAllowed"/> as for <see cref="SaveOfferAsync"/>,
    /// <see cref="Enums.PluginHostAccessFailure.NotFound"/> for a key the plugin never saved.
    /// </exception>
    Task RemoveOfferAsync(string key, CancellationToken ct);
}
