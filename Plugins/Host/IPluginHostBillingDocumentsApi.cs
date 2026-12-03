namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>
/// Optional capability of the host API: reads every issued billing document page by page, for the first load of a ledger
/// and for repair after an outage. It extends <see cref="IPluginHostApi"/>, which does not change, so a plugin checks with a
/// type test (<c>call.Host is IPluginHostBillingDocumentsApi documents</c>). Since 3.19.0.
/// </summary>
/// <remarks>
/// <para>
/// It reads the documents of every client, so the host offers it only to a plugin whose manifest declares
/// <see cref="Manifest.PluginCapabilities.AccountingSync"/> and that an administrator has enabled, and only on an
/// admin-area call. Any other call throws <see cref="PluginHostAccessException"/> with
/// <see cref="Enums.PluginHostAccessFailure.NotAllowed"/>, without reading anything.
/// </para>
/// <para>
/// A document carries the same data as in a <see cref="Accounting.BillingDocumentEvent"/>, including its
/// <see cref="Accounting.BillingDocument.Version"/>, so a plugin that writes only newer versions can run a backfill while
/// events keep arriving.
/// </para>
/// </remarks>
public interface IPluginHostBillingDocumentsApi : IPluginHostApi
{
    /// <summary>The most documents one page may hold.</summary>
    const int MaxPageSize = 100;

    /// <summary>Reads one page of billing documents.</summary>
    /// <param name="query">Which documents and which page.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The page; empty with no next cursor when nothing matches.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="query"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The page size is out of range, or the cursor is not one this query issued.</exception>
    /// <exception cref="PluginHostAccessException">The plugin or the call may not read billing documents.</exception>
    Task<BillingDocumentPage> GetBillingDocumentsAsync(BillingDocumentQuery query, CancellationToken ct);
}
