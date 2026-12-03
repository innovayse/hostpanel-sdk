namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// The accounting state of a <see cref="Accounting.BillingDocument"/>, coarser than the host's own invoice states so it
/// maps onto any ledger. Values are explicit and only ever appended; a plugin treats an unknown value as <see cref="Open"/>.
/// </summary>
public enum BillingDocumentStatus
{
    /// <summary>Issued and not fully settled: an unpaid, overdue or partly paid invoice, or an issued credit note.</summary>
    Open = 0,

    /// <summary>Fully settled: an invoice paid in full, or a credit note applied or refunded.</summary>
    Settled = 1,

    /// <summary>Settled, then refunded in part.</summary>
    PartiallyRefunded = 2,

    /// <summary>Settled, then refunded in full.</summary>
    Refunded = 3,

    /// <summary>Cancelled or voided; it no longer asks for or gives money.</summary>
    Voided = 4,
}
