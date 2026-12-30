using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Identity;

namespace Hostpanel.Sdk.Plugins.Fulfilment;

/// <summary>Handed to <see cref="IFulfilmentPlugin.AdviseRefundAsync"/> before any money moves back.</summary>
/// <param name="InvoiceId">The paid invoice an admin wants to refund.</param>
/// <param name="ClientId">The host's client id.</param>
/// <param name="ClientRef">
/// The plugin's own reference to the client: the same opaque value an endpoint call of this plugin for this client
/// carries in <see cref="Endpoints.PluginCaller.ClientRef"/>, so what a plugin sold can be joined with what its endpoints
/// see. It differs between plugins and cannot be turned back into <paramref name="ClientId"/>.
/// </param>
/// <param name="Account">The client's external account, or null.</param>
/// <param name="Lines">Every product line on the invoice.</param>
/// <param name="RequestedAmount">What the admin asked to refund, in <paramref name="Currency"/>.</param>
/// <param name="Currency">ISO 4217 alpha code of the invoice.</param>
public sealed partial record RefundAdviceContext(
    int InvoiceId,
    int ClientId,
    [property: SecretMember] string ClientRef,
    ExternalAccount? Account,
    IReadOnlyList<FulfilmentLine> Lines,
    decimal RequestedAmount,
    string Currency)
{
    /// <summary>
    /// The invoice's total in its currency, tax and lines of no product (a domain, a fee) included and applied account credit
    /// taken off: the most that can ever be refunded. <see cref="Lines"/> are net of tax and hold product lines only. Since 3.24.0.
    /// </summary>
    public decimal InvoiceTotal { get; init; }

    /// <summary>
    /// The account credit that paid a part of the invoice, in its currency. <see cref="InvoiceTotal"/> is already without
    /// it, so the two together are what the client gave for the whole invoice. Since 3.24.0.
    /// </summary>
    public decimal AccountCredit { get; init; }

    /// <summary>
    /// What was already refunded on the invoice before this request, gateway refunds still waiting for their payout
    /// included; <see cref="RequestedAmount"/> comes on top. Since 3.24.0.
    /// </summary>
    public decimal AmountRefunded { get; init; }

    /// <summary>The tax rate of the invoice in percent, such as 20. Since 3.24.0.</summary>
    public decimal TaxRate { get; init; }

    /// <summary>
    /// The two-letter language of the admin who refunds, such as <c>en</c>: write <see cref="RefundAdvice.Reason"/> in it.
    /// Since 3.24.0.
    /// </summary>
    public string Language { get; init; } = "en";
}
