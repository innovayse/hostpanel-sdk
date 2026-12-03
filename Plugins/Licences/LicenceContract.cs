using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Plugins.StoredCredentials;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>
/// Checks a plugin author runs in the plugin's own tests to prove it keeps the promises of
/// <see cref="ILicenceProviderPlugin"/> that the compiler cannot see: an issue that never buys twice, a cancel that is safe to
/// repeat, outcomes instead of exceptions, well formed products and licences, no secret in a result. Each check calls the
/// plugin against a vendor the test has arranged (a stub server, or a recorded exchange) and throws
/// <see cref="PluginContractViolationException"/> naming the promise that was broken. Nothing here depends on a test framework.
/// </summary>
public static class LicenceContract
{
    /// <summary>The checks this contract shares with the other contracts, worded for a licence vendor.</summary>
    private static readonly ContractChecks Checks = new(new ContractWords("licence", "a licence", "vendor", nameof(LicenceDetails.ProvisioningRef), "the licence was bought again. A repeat with the same reference and binding must answer AlreadyApplied."));

    /// <summary>
    /// Calls <see cref="ILicenceProviderPlugin.IssueLicenceAsync"/> repeatedly with one context and asserts the promise of that
    /// method: the first call issues the licence (or finds the one an earlier attempt issued), every later call answers
    /// <see cref="PanelOperationOutcome.AlreadyApplied"/> with the same reference, and no call throws. The caller arranges a
    /// vendor that accepts the issue.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The issue to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call, so the test can assert more about it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, issued again, or changed the reference.</exception>
    public static Task<ValueResult<LicenceDetails, PanelRefusalReason>> AssertIssueIsIdempotentAsync(
        ILicenceProviderPlugin plugin,
        LicenceIssueContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertCreateIsIdempotentAsync<ValueResult<LicenceDetails, PanelRefusalReason>, PanelRefusalReason>(
            nameof(ILicenceProviderPlugin.IssueLicenceAsync),
            () => plugin.IssueLicenceAsync(context, ct),
            calls,
            result => result.Value?.ProvisioningRef);
    }

    /// <summary>
    /// Calls <see cref="ILicenceProviderPlugin.RebindLicenceAsync"/> repeatedly with one binding and asserts that every call
    /// answers <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c> with a licence bound to that address. The caller
    /// arranges a licence the vendor can move.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The rebind to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, answered an outcome that does not fit, or the first call answered a malformed licence or one bound elsewhere.</exception>
    public static async Task<ValueResult<LicenceDetails, PanelRefusalReason>> AssertRebindIsIdempotentAsync(
        ILicenceProviderPlugin plugin,
        LicenceRebindContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        const string operation = nameof(ILicenceProviderPlugin.RebindLicenceAsync);
        var first = await Checks.AssertIsIdempotentAsync<ValueResult<LicenceDetails, PanelRefusalReason>, PanelRefusalReason>(
            operation,
            () => plugin.RebindLicenceAsync(context, ct),
            calls);
        if (first.Value is { } licence)
        {
            CheckLicence(operation, licence);
            if (licence.Binding != context.Binding)
            {
                throw new PluginContractViolationException($"{operation} answered a licence bound to another address than the one asked for.");
            }
        }

        return first;
    }

    /// <summary>
    /// Calls <see cref="ILicenceProviderPlugin.SuspendLicenceAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>. The caller arranges an active licence.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The suspend to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered an outcome that does not fit.</exception>
    public static Task<PanelActionResult> AssertSuspendIsIdempotentAsync(
        ILicenceProviderPlugin plugin,
        PanelSuspendContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(ILicenceProviderPlugin.SuspendLicenceAsync), () => plugin.SuspendLicenceAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="ILicenceProviderPlugin.UnsuspendLicenceAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>. The caller arranges a suspended licence.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The unsuspend to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered an outcome that does not fit.</exception>
    public static Task<PanelActionResult> AssertUnsuspendIsIdempotentAsync(
        ILicenceProviderPlugin plugin,
        PanelAccountContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(ILicenceProviderPlugin.UnsuspendLicenceAsync), () => plugin.UnsuspendLicenceAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="ILicenceProviderPlugin.CancelLicenceAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>: a cancel is safe to repeat. The caller arranges an active licence.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The cancel to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered an outcome that does not fit.</exception>
    public static Task<PanelActionResult> AssertCancelIsIdempotentAsync(
        ILicenceProviderPlugin plugin,
        PanelTerminateContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(ILicenceProviderPlugin.CancelLicenceAsync), () => plugin.CancelLicenceAsync(context, ct), calls);
    }

    /// <summary>
    /// Asserts how the plugin treats a licence the vendor does not hold: the read, the rebind, the suspend and the unsuspend
    /// answer <c>NotFound</c> (the changes may answer <c>NotSupported</c> when the vendor lacks them), and the cancel answers
    /// only <c>AlreadyApplied</c>, because a licence that is not there is already cancelled. No call throws. The caller
    /// arranges a vendor that holds no licence under the reference in <paramref name="unknownLicence"/>.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="unknownLicence">The reseller account and a reference the vendor does not know.</param>
    /// <param name="productId">A product the vendor sells, for the rebind.</param>
    /// <param name="binding">An address the vendor accepts, for the rebind.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when every check passed.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/> or answered an outcome the promise does not allow.</exception>
    public static async Task AssertUnknownLicenceIsNotFoundAsync(
        ILicenceProviderPlugin plugin,
        PanelAccountContext unknownLicence,
        string productId,
        LicenceBinding binding,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(unknownLicence);
        ArgumentNullException.ThrowIfNull(productId);
        ArgumentNullException.ThrowIfNull(binding);

        var server = unknownLicence.Server;
        var service = unknownLicence.Service;
        var reason = ContractChecks.UnknownTargetActionReason;

        await Checks.ExpectAsync<ValueResult<LicenceDetails, PanelRefusalReason>, PanelRefusalReason>(
            nameof(ILicenceProviderPlugin.GetLicenceAsync),
            () => plugin.GetLicenceAsync(unknownLicence, ct),
            PanelOperationOutcome.NotFound);
        await Checks.ExpectAsync<ValueResult<LicenceDetails, PanelRefusalReason>, PanelRefusalReason>(
            nameof(ILicenceProviderPlugin.RebindLicenceAsync),
            () => plugin.RebindLicenceAsync(new LicenceRebindContext(server, service, productId, binding, reason), ct),
            PanelOperationOutcome.NotFound,
            PanelOperationOutcome.NotSupported);
        await Checks.ExpectAsync<PanelActionResult, PanelRefusalReason>(
            nameof(ILicenceProviderPlugin.SuspendLicenceAsync),
            () => plugin.SuspendLicenceAsync(new PanelSuspendContext(server, service, reason), ct),
            PanelOperationOutcome.NotFound,
            PanelOperationOutcome.NotSupported);
        await Checks.ExpectAsync<PanelActionResult, PanelRefusalReason>(
            nameof(ILicenceProviderPlugin.UnsuspendLicenceAsync),
            () => plugin.UnsuspendLicenceAsync(unknownLicence, ct),
            PanelOperationOutcome.NotFound,
            PanelOperationOutcome.NotSupported);
        await Checks.ExpectAsync<PanelActionResult, PanelRefusalReason>(
            nameof(ILicenceProviderPlugin.CancelLicenceAsync),
            () => plugin.CancelLicenceAsync(new PanelTerminateContext(server, service, reason), ct),
            PanelOperationOutcome.AlreadyApplied);
    }

    /// <summary>
    /// Reads a licence the vendor holds and asserts that it is well formed: the read succeeds with a licence that has a
    /// reference and a product, a defined status and a binding <see cref="LicenceBinding.TryParse"/> accepts unchanged. The
    /// caller arranges a vendor that holds the licence.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="knownLicence">The reseller account and a licence it holds.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The licence the plugin read.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="knownLicence"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, did not succeed, or answered a malformed licence.</exception>
    public static async Task<LicenceDetails> AssertLicenceIsWellFormedAsync(
        ILicenceProviderPlugin plugin,
        PanelAccountContext knownLicence,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(knownLicence);

        const string operation = nameof(ILicenceProviderPlugin.GetLicenceAsync);
        var result = await Checks.AssertReadAnswersValueAsync<ValueResult<LicenceDetails, PanelRefusalReason>, PanelRefusalReason>(
            operation,
            () => plugin.GetLicenceAsync(knownLicence, ct),
            false);
        if (result.Value is not { } licence)
        {
            throw new PluginContractViolationException($"{operation} answered Succeeded without a licence.");
        }

        CheckLicence(operation, licence);

        return licence;
    }

    /// <summary>
    /// Lists the products and asserts that the listing is well formed: it succeeds with a list (or is not supported), and every
    /// product has an id and a name, at least one defined binding kind without repeats, and an id no other product has.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The reseller account.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The products the plugin listed, or an empty list when it does not support the listing.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered an outcome that does not fit, or listed a malformed or repeated product.</exception>
    public static async Task<IReadOnlyList<LicenceProduct>> AssertProductsAreWellFormedAsync(
        ILicenceProviderPlugin plugin,
        LicenceCatalogContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        const string operation = nameof(ILicenceProviderPlugin.ListLicenceProductsAsync);
        var result = await Checks.AssertReadAnswersValueAsync<ValueResult<IReadOnlyList<LicenceProduct>, PanelRefusalReason>, PanelRefusalReason>(
            operation,
            () => plugin.ListLicenceProductsAsync(context, ct),
            true);
        var products = result.Value ?? [];
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var product in products)
        {
            if (product is null || string.IsNullOrWhiteSpace(product.Id) || string.IsNullOrWhiteSpace(product.Name))
            {
                throw new PluginContractViolationException($"{operation} returned a product without an Id or a Name.");
            }

            if (product.Bindings is null || product.Bindings.Count == 0 || !product.Bindings.All(Enum.IsDefined) || product.Bindings.Distinct().Count() != product.Bindings.Count)
            {
                throw new PluginContractViolationException($"{operation} returned a product whose Bindings are empty, repeated or not defined.");
            }

            if (!ids.Add(product.Id))
            {
                throw new PluginContractViolationException($"{operation} returned a product id twice. Each product must be listed once.");
            }
        }

        return products;
    }

    /// <summary>
    /// Calls <see cref="ILicenceProviderPlugin.TestLicenceConnectionAsync"/> and asserts that it answers instead of throwing,
    /// whatever the vendor: an unreachable or refusing vendor is an outcome. The caller arranges the vendor and compares the
    /// returned outcome with what it arranged.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The reseller account to test.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result, so the test can assert the outcome it arranged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/> or broke the shape of a test result.</exception>
    public static Task<PanelConnectionTestResult> AssertTestConnectionAnswersAsync(
        ILicenceProviderPlugin plugin,
        PanelTestConnectionContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertTestConnectionAnswersAsync(nameof(ILicenceProviderPlugin.TestLicenceConnectionAsync), () => plugin.TestLicenceConnectionAsync(context, ct));
    }

    /// <summary>
    /// Asserts that the printed form of a result, a context or any other object the plugin produced contains none of the
    /// given secrets: the reseller credentials and the licence key the test fed in or the vendor answered.
    /// </summary>
    /// <param name="value">The object to print.</param>
    /// <param name="secrets">The secret values that must not appear. A <see langword="null"/> or empty value is skipped.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="secrets"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The printed form contains one of the secrets. The message does not repeat it.</exception>
    public static void AssertHidesSecrets(object value, params string?[] secrets)
    {
        Checks.AssertHidesSecrets(value, secrets);
    }

    /// <summary>Asserts that one licence is well formed.</summary>
    /// <param name="operation">The operation's name, for the message.</param>
    /// <param name="licence">The licence the plugin answered.</param>
    /// <exception cref="PluginContractViolationException">The licence has no reference or product, an undefined status, or a binding that is not normalised.</exception>
    private static void CheckLicence(string operation, LicenceDetails licence)
    {
        if (string.IsNullOrWhiteSpace(licence.ProvisioningRef) || string.IsNullOrWhiteSpace(licence.ProductId))
        {
            throw new PluginContractViolationException($"{operation} answered a licence without a ProvisioningRef or a ProductId.");
        }

        if (!Enum.IsDefined(licence.Status))
        {
            throw new PluginContractViolationException($"{operation} answered a licence whose Status is not a {nameof(LicenceStatus)}.");
        }

        if (licence.Binding is null || !LicenceBinding.TryParse(licence.Binding.Value, out var parsed) || parsed != licence.Binding)
        {
            throw new PluginContractViolationException($"{operation} answered a licence whose Binding is missing or not built by LicenceBinding.TryParse.");
        }
    }
}
