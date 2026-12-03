using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// A certificate authority (or a reseller of one) as a plugin: the operations the host needs to sell TLS certificates to its
/// clients. A certificate is a service provisioned on an authority account the host knows as a server, so the plugin type
/// stays <see cref="PluginType.Provisioning"/>: a plugin opts in by implementing this interface on its provisioning class and
/// lists <see cref="PluginCapabilities.Certificate"/> in its manifest. The host checks for the interface at run time.
/// </summary>
/// <remarks>
/// <para>
/// Vocabulary. The authority account arrives in each call as a <see cref="PanelServerConnection"/> (its credentials in
/// <see cref="PanelServerConnection.Username"/>, <see cref="PanelServerConnection.ApiToken"/> and
/// <see cref="PanelServerConnection.AccountId"/>), the order as a <see cref="PanelService"/> whose
/// <see cref="PanelService.ProvisioningRef"/> is the reference <see cref="OrderAsync"/> answered, and the answers are
/// <see cref="ValueResult{TValue,TReason}"/> and <see cref="PanelActionResult"/> with a <see cref="PanelOperationOutcome"/> and a
/// <see cref="PanelRefusalReason"/>. One plugin serves every account of its type and keeps no state between calls apart from
/// what it writes to its plugin store.
/// </para>
/// <para>
/// Network. The plugin takes an <see cref="IPanelTransport"/> in its constructor and sends every request on the client it
/// creates; it never builds its own <see cref="HttpClient"/>.
/// </para>
/// <para>
/// Outcomes. A refusal, a missing order and an operation the authority does not have are outcomes, never exceptions; the
/// authority's own text is logged by the plugin and never returned. A plugin throws only when it does not know what happened,
/// for example when the authority could not be reached; the host then treats the call as unfinished and retries it. An
/// unreachable authority is never reported as <see cref="CertificateStatus.Issued"/>: a status the plugin cannot read is an
/// exception, and work the authority finishes later is <see cref="PanelOperationOutcome.Pending"/> or a non final status.
/// </para>
/// <para>
/// Idempotency. Buying is not reversible, so an order is keyed by <see cref="CertificateOrderContext.ServiceReference"/>, which
/// the host stores before the first call. Before every <see cref="OrderAsync"/> the host calls <see cref="FindOrderAsync"/>
/// with that reference, and <see cref="OrderAsync"/> itself answers an order the authority already holds under the reference
/// with <see cref="PanelOperationOutcome.AlreadyApplied"/> and the same <see cref="CertificateOrderState.ProvisioningRef"/>.
/// A plugin whose authority cannot search by a reseller reference keeps the mapping in its plugin store, written before the
/// order is placed. <see cref="RenewAsync"/> is keyed the same way by the new order's reference. <see cref="CancelAsync"/> and
/// <see cref="RevokeAsync"/> answer <c>AlreadyApplied</c> for an order already cancelled or revoked.
/// <see cref="ReissueAsync"/> is not idempotent by nature and is sent only on a request. <see cref="CertificateContract"/>
/// checks these promises in a plugin's own tests.
/// </para>
/// <para>
/// Keys and personal data. The contract never accepts a private key and never returns one: the client generates the key
/// with the CSR and keeps it. A CSR is not secret but identifies the client, so contexts print it masked and neither the plugin
/// nor the host logs it. The approver address and the organization contact print masked as well.
/// </para>
/// <para>
/// Termination. When a certificate service ends, the host calls <see cref="CancelAsync"/> for an order that is not issued.
/// It calls <see cref="RevokeAsync"/> for an issued certificate only when the plugin declares
/// <see cref="Manifest.PluginCapabilities.CertificateRevoke"/> and the operator allows it, because a revocation cannot be undone
/// and is often not refunded. Without the capability the host hides revoke and a termination only cancels.
/// </para>
/// <para>
/// Cancellation. Every operation takes a token and honours it; a cancelled call throws <see cref="OperationCanceledException"/>.
/// New operations always arrive as new interfaces, never as members of this one.
/// </para>
/// </remarks>
public interface IProvisioningCertificatePlugin : IProvisioningPlugin
{
    /// <summary>Lists the products the authority account can order. Read only; safe to repeat.</summary>
    /// <param name="context">The authority account.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with every product once (an empty list when there is none), or <c>Refused</c>.</returns>
    Task<ValueResult<IReadOnlyList<CertificateProduct>, PanelRefusalReason>> ListProductsAsync(CertificateCatalogContext context, CancellationToken ct);

    /// <summary>
    /// Places an order. Idempotent on <see cref="CertificateOrderContext.ServiceReference"/>: an order the authority (or the
    /// plugin store) already holds under it is answered <see cref="PanelOperationOutcome.AlreadyApplied"/> with its state and
    /// reference, and is neither bought again nor changed.
    /// </summary>
    /// <param name="context">The account, the service, the reference, the product, the term, the CSR, the names, the validation and the organization.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>
    /// <c>Succeeded</c> or <c>AlreadyApplied</c> with the order, <c>Pending</c> when the authority accepted the request but has
    /// not assigned an order yet, or a refusal: <see cref="PanelRefusalReason.ProductUnknown"/>,
    /// <see cref="PanelRefusalReason.CsrInvalid"/>, <see cref="PanelRefusalReason.DcvMethodNotAllowed"/>,
    /// <see cref="PanelRefusalReason.LimitReached"/> (for example no balance) and others.
    /// </returns>
    Task<ValueResult<CertificateOrderState, PanelRefusalReason>> OrderAsync(CertificateOrderContext context, CancellationToken ct);

    /// <summary>Finds the order placed under a service reference, so a retry after a lost answer never buys twice. Read only; safe to repeat.</summary>
    /// <param name="context">The account and the reference.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with the order, <c>NotFound</c> when no order was placed under the reference, or <c>Refused</c>.</returns>
    Task<ValueResult<CertificateOrderState, PanelRefusalReason>> FindOrderAsync(CertificateFindContext context, CancellationToken ct);

    /// <summary>Reads where an order stands, with its validation steps. Read only; safe to repeat. The host polls it until the order reaches a final status.</summary>
    /// <param name="context">The account and the order.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with the state, <c>NotFound</c> or <c>Refused</c>.</returns>
    Task<ValueResult<CertificateOrderState, PanelRefusalReason>> GetStatusAsync(PanelAccountContext context, CancellationToken ct);

    /// <summary>Downloads the issued certificate and its chain. Read only; safe to repeat. Never answers a private key.</summary>
    /// <param name="context">The account and the order.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with the certificate, <c>NotFound</c>, or <c>Refused</c> with <see cref="PanelRefusalReason.NotIssuedYet"/> before issuance.</returns>
    Task<ValueResult<IssuedCertificate, PanelRefusalReason>> DownloadAsync(PanelAccountContext context, CancellationToken ct);

    /// <summary>
    /// Reissues the certificate of an order with a new CSR and names, within the order's validity and its product's limits.
    /// Not idempotent by nature: each call starts a new issuance, so the host sends it only on a request. The answer carries
    /// the order's reference, which may change when the authority opens a new order for the reissue.
    /// </summary>
    /// <param name="context">The account, the order, the new CSR, the names and the validation.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with the order, <c>NotFound</c>, <c>NotSupported</c>, or a refusal (<see cref="PanelRefusalReason.CsrInvalid"/>, <see cref="PanelRefusalReason.NotIssuedYet"/> among others).</returns>
    Task<ValueResult<CertificateOrderState, PanelRefusalReason>> ReissueAsync(CertificateReissueContext context, CancellationToken ct);

    /// <summary>
    /// Renews an order as a new order linked to the old one. Idempotent on the new order's
    /// <see cref="CertificateOrderContext.ServiceReference"/>, exactly like <see cref="OrderAsync"/>.
    /// </summary>
    /// <param name="context">The new order and the reference of the order it renews.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The same answers as <see cref="OrderAsync"/>.</returns>
    Task<ValueResult<CertificateOrderState, PanelRefusalReason>> RenewAsync(CertificateRenewContext context, CancellationToken ct);

    /// <summary>
    /// Cancels an order that is not issued yet, with the refund the authority grants. Idempotent: an order already cancelled
    /// or rejected is <c>AlreadyApplied</c>. An issued certificate is not cancelled: the answer is <c>Refused</c> and the host
    /// decides whether to revoke it.
    /// </summary>
    /// <param name="context">The account, the order and the host's reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>AlreadyApplied</c>, <c>NotFound</c>, <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> CancelAsync(CertificateActionContext context, CancellationToken ct);

    /// <summary>
    /// Revokes an issued certificate. Irreversible. Idempotent: a certificate already revoked is <c>AlreadyApplied</c>. A
    /// certificate that is not issued is <c>Refused</c> with <see cref="PanelRefusalReason.NotIssuedYet"/>. A plugin that does not
    /// declare <see cref="Manifest.PluginCapabilities.CertificateRevoke"/> answers <c>NotSupported</c>, and the host does not call it.
    /// </summary>
    /// <param name="context">The account, the order and the host's reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>AlreadyApplied</c>, <c>NotFound</c>, <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> RevokeAsync(CertificateActionContext context, CancellationToken ct);

    /// <summary>
    /// Checks that the host can reach the authority with the saved credentials. Unlike every other operation it does not throw
    /// for an authority that cannot be reached: that is the answer it exists to give. It changes nothing.
    /// </summary>
    /// <param name="context">The account to test.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The outcome.</returns>
    Task<PanelConnectionTestResult> TestServerConnectionAsync(PanelTestConnectionContext context, CancellationToken ct);
}
