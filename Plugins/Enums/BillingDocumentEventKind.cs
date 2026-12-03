namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// What happened to a billing document (<see cref="Accounting.BillingDocumentEvent"/>). All values are explicit so a value
/// appended later never renumbers these; a plugin ignores a value it does not know.
/// </summary>
public enum BillingDocumentEventKind
{
    /// <summary>An invoice left draft and was issued to the client.</summary>
    InvoiceIssued = 0,

    /// <summary>An issued invoice changed: its lines, dates, tax or applied credit.</summary>
    InvoiceUpdated = 1,

    /// <summary>An invoice became paid in full.</summary>
    InvoicePaid = 2,

    /// <summary>An issued invoice was cancelled and no longer asks for payment.</summary>
    InvoiceVoided = 3,

    /// <summary>A payment was recorded against an invoice; <see cref="Accounting.BillingDocumentEvent.Payment"/> holds it.</summary>
    PaymentRecorded = 4,

    /// <summary>
    /// A recorded payment was taken back (a chargeback or a correction); <see cref="Accounting.BillingDocumentEvent.Payment"/>
    /// holds the reversal.
    /// </summary>
    PaymentReversed = 5,

    /// <summary>Money was refunded on an invoice; <see cref="Accounting.BillingDocumentEvent.Refund"/> holds this refund's amount and date.</summary>
    Refunded = 6,

    /// <summary>A credit note was issued; the document is the credit note and names the invoice it credits.</summary>
    CreditNoteIssued = 7,

    /// <summary>An issued credit note was voided.</summary>
    CreditNoteVoided = 8,

    /// <summary>
    /// An issued credit note was applied in full (to the client's credit balance or an invoice) and is settled; the document
    /// is the credit note.
    /// </summary>
    CreditNoteApplied = 9,
}
