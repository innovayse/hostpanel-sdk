using Hostpanel.Sdk.Plugins.Accounting;

namespace Hostpanel.Sdk.Plugins.Host;

/// <summary>One page of billing documents, ordered by document id.</summary>
/// <param name="Documents">The documents of the page, each as it stands now.</param>
/// <param name="NextCursor">The cursor of the next page, or <see langword="null"/> when this is the last one.</param>
public sealed record BillingDocumentPage(IReadOnlyList<BillingDocument> Documents, string? NextCursor);
