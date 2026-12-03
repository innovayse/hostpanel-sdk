namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>The kind of a <see cref="Accounting.BillingDocument"/>. Values are explicit and only ever appended.</summary>
public enum BillingDocumentKind
{
    /// <summary>A sales invoice.</summary>
    Invoice = 0,

    /// <summary>A credit note that reduces what an invoice asks for, or returns money on it.</summary>
    CreditNote = 1,
}
