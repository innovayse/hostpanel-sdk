using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>
/// A software licence vendor as a plugin: the operations the host needs to sell licences that are bound to the IP address or
/// the host name of a client's server. A licence is a service provisioned against a reseller account the host keeps as a
/// server, exactly like a hosting account, so the plugin type stays <see cref="PluginType.Provisioning"/>: a plugin opts in by
/// implementing this interface on its provisioning class, and the manifest lists <see cref="PluginCapabilities.Licence"/> and
/// the module ids it serves in <see cref="PluginManifest.ServerModules"/>.
/// </summary>
/// <remarks>
/// <para>
/// The vocabulary is the one of <see cref="IProvisioningPanelPlugin"/>: the reseller account arrives in each call as a
/// <see cref="PanelServerConnection"/> (its credentials are secrets the host stores encrypted), the service as a
/// <see cref="PanelService"/> whose <see cref="PanelService.ProvisioningRef"/> is the reference
/// <see cref="IssueLicenceAsync"/> or <see cref="RebindLicenceAsync"/> answered last, and the answers are
/// <see cref="PanelActionResult"/> and <see cref="ValueResult{TValue,TReason}"/> with a <see cref="PanelOperationOutcome"/> and
/// a <see cref="PanelRefusalReason"/>. One plugin serves every reseller account of its type and keeps no state between calls.
/// </para>
/// <para>
/// Network. The plugin takes an <see cref="IPanelTransport"/> in its constructor and sends every request on the client it
/// creates; it never builds its own <see cref="HttpClient"/>.
/// </para>
/// <para>
/// Outcomes. A refusal, a missing licence and an operation the vendor does not have are outcomes, never exceptions. A
/// refusal carries a <see cref="PanelRefusalReason"/> (<see cref="PanelRefusalReason.AddressInvalid"/> and
/// <see cref="PanelRefusalReason.AddressTaken"/> for an address, <see cref="PanelRefusalReason.PackageUnknown"/> for a product,
/// <see cref="PanelRefusalReason.LimitReached"/> for an exhausted reseller balance, <see cref="PanelRefusalReason.AccessDenied"/>
/// for credentials that may not do this), never the vendor's text. A plugin throws only when it does not know what happened,
/// for example when the vendor could not be reached; the host then keeps the service pending and retries, which is safe
/// because of the next paragraph. A licence is never reported issued unless the vendor said so.
/// </para>
/// <para>
/// Idempotency. The host retries after a lost answer, so a repeat must end in the same state as the first call and answer a
/// success. An issue first looks for a licence the reseller account already holds for the same product and binding: when it
/// is this service's licence (by <see cref="LicenceIssueContext.Reference"/> where the vendor stores one, otherwise by the
/// product and the binding), the answer is <see cref="PanelOperationOutcome.AlreadyApplied"/> with that licence, and no second
/// licence is bought. A rebind to the address the licence already has, a suspend of a suspended licence and an unsuspend of an
/// active one are <c>AlreadyApplied</c>. A cancel of a licence that is already cancelled or gone is <c>AlreadyApplied</c>, never
/// <c>NotFound</c>. <see cref="LicenceContract"/> checks these promises in a plugin's own tests.
/// </para>
/// <para>
/// Secrets. The reseller credentials and <see cref="LicenceDetails.LicenceKey"/> are secrets. A result never contains a
/// credential, and neither does a log line or an exception message of the plugin. The vendor's own error text is never
/// returned either: the plugin logs it and answers a <see cref="PanelRefusalReason"/>.
/// </para>
/// <para>
/// Cancellation. Every operation takes a token and honours it; a cancelled call throws <see cref="OperationCanceledException"/>
/// and the host treats it like any unfinished call.
/// </para>
/// <para>
/// New operations always arrive as new interfaces, never as members of this one, so that a plugin built on an earlier
/// version keeps compiling and loading.
/// </para>
/// </remarks>
public interface ILicenceProviderPlugin : IProvisioningPlugin
{
    /// <summary>Lists the licence products the reseller account can issue. Read only; safe to repeat.</summary>
    /// <param name="context">The reseller account.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with every product once (an empty list when there is none), <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<ValueResult<IReadOnlyList<LicenceProduct>, PanelRefusalReason>> ListLicenceProductsAsync(LicenceCatalogContext context, CancellationToken ct);

    /// <summary>
    /// Issues a licence of a product bound to an address. Idempotent: a licence of this service that the reseller account
    /// already holds for the product and the binding is answered <see cref="PanelOperationOutcome.AlreadyApplied"/> with its
    /// reference, and is neither bought again nor changed. A licence the vendor has accepted but not activated yet is answered
    /// <c>Succeeded</c> with <see cref="LicenceStatus.Pending"/>; the host keeps the service pending until a read reports it active.
    /// </summary>
    /// <param name="context">The reseller account, the service, the client, the product, the binding and the host's reference.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The issued or existing licence, or a refusal (<see cref="PanelRefusalReason.AddressInvalid"/>, <see cref="PanelRefusalReason.AddressTaken"/>, <see cref="PanelRefusalReason.PackageUnknown"/> and <see cref="PanelRefusalReason.LimitReached"/> among others).</returns>
    Task<ValueResult<LicenceDetails, PanelRefusalReason>> IssueLicenceAsync(LicenceIssueContext context, CancellationToken ct);

    /// <summary>Reads a licence: its binding, its status and its term. Read only; safe to repeat.</summary>
    /// <param name="context">The reseller account and the licence.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> with the licence, <c>NotFound</c> or <c>Refused</c>.</returns>
    Task<ValueResult<LicenceDetails, PanelRefusalReason>> GetLicenceAsync(PanelAccountContext context, CancellationToken ct);

    /// <summary>
    /// Moves a licence to another address. A vendor that cannot change the address in place cancels the old licence and issues
    /// a new one, and answers the new <see cref="LicenceDetails.ProvisioningRef"/>, which the host stores. Idempotent: a licence
    /// of this service already bound to the address is <c>AlreadyApplied</c> with its reference.
    /// </summary>
    /// <param name="context">The reseller account, the licence and the new binding.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c> or <c>AlreadyApplied</c> with the licence as it is now, <c>NotFound</c>, <c>NotSupported</c> or a refusal (<see cref="PanelRefusalReason.AddressInvalid"/> and <see cref="PanelRefusalReason.AddressTaken"/> among others).</returns>
    Task<ValueResult<LicenceDetails, PanelRefusalReason>> RebindLicenceAsync(LicenceRebindContext context, CancellationToken ct);

    /// <summary>Suspends a licence: the licensed software stops until <see cref="UnsuspendLicenceAsync"/>. Idempotent: a suspended licence is a success.</summary>
    /// <param name="context">The reseller account, the licence and the host's reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>AlreadyApplied</c>, <c>NotFound</c>, <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> SuspendLicenceAsync(PanelSuspendContext context, CancellationToken ct);

    /// <summary>Lifts a suspension. Idempotent: a licence that is not suspended is a success.</summary>
    /// <param name="context">The reseller account and the licence.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>AlreadyApplied</c>, <c>NotFound</c>, <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> UnsuspendLicenceAsync(PanelAccountContext context, CancellationToken ct);

    /// <summary>
    /// Cancels a licence for good, so the vendor stops billing it. Idempotent: a licence that is already cancelled, expired or
    /// gone is <see cref="PanelOperationOutcome.AlreadyApplied"/>, never <c>NotFound</c>. When the vendor refuses and the
    /// licence is still active, the answer is <c>Refused</c>.
    /// </summary>
    /// <param name="context">The reseller account, the licence and the host's reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Refused</c>.</returns>
    Task<PanelActionResult> CancelLicenceAsync(PanelTerminateContext context, CancellationToken ct);

    /// <summary>
    /// Checks that the host can reach the vendor with the saved reseller credentials. Unlike every other operation it does not
    /// throw for a vendor that cannot be reached: that is the answer it exists to give. It changes nothing at the vendor.
    /// </summary>
    /// <param name="context">The reseller account to test.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The outcome, with the number of licences the account holds when the vendor says.</returns>
    Task<PanelConnectionTestResult> TestLicenceConnectionAsync(PanelTestConnectionContext context, CancellationToken ct);
}
