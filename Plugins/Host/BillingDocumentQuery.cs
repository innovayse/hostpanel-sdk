using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>Which billing documents one page of <see cref="IPluginHostBillingDocumentsApi.GetBillingDocumentsAsync"/> reads.</summary>
/// <param name="Kind">Invoices or credit notes.</param>
/// <param name="ChangedSince">
/// Only documents whose last change is at or after this moment (UTC); <see langword="null"/> reads them all. Draft
/// invoices are never read.
/// </param>
/// <param name="Cursor">
/// The <see cref="BillingDocumentPage.NextCursor"/> of the page before, or <see langword="null"/> for the first page. It is
/// opaque and bound to the query it came from; a cursor of another query is refused.
/// </param>
/// <param name="ClientId">
/// Only the documents of this host client (<see cref="Accounting.BillingParty.ClientId"/>); <see langword="null"/> reads
/// every client. Part of the query, so a cursor is bound to it too. Since 3.19.0.
/// </param>
/// <param name="PageSize">How many documents to read, from 1 to <see cref="IPluginHostBillingDocumentsApi.MaxPageSize"/>.</param>
public sealed record BillingDocumentQuery(
    BillingDocumentKind Kind,
    DateTimeOffset? ChangedSince = null,
    string? Cursor = null,
    int PageSize = IPluginHostBillingDocumentsApi.MaxPageSize,
    int? ClientId = null);
