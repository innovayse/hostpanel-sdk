using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Plugins.StoredCredentials;

namespace Hostpanel.Sdk.Plugins.VirtualServers;

/// <summary>
/// Checks a plugin author runs in the plugin's own tests to prove it keeps the promises of
/// <see cref="IVirtualServerPlugin"/> that the compiler cannot see: idempotent retries, outcomes instead of exceptions, no
/// secret in a result, a well formed catalogue. Each check calls the plugin against a platform the test has arranged (a
/// stub server, or a recorded exchange) and throws <see cref="PluginContractViolationException"/> naming the promise that
/// was broken. Nothing here depends on a test framework.
/// </summary>
public static class VirtualServerContract
{
    /// <summary>The password the not found check sends; it is never a real one.</summary>
    private const string CheckPassword = "contract-check-password";

    /// <summary>The checks this contract shares with the other contracts, worded for a virtual server platform.</summary>
    private static readonly ContractChecks Checks = new(new ContractWords("server", "a server", "platform", nameof(VirtualServerInstance.ProvisioningRef), "the server was created again. A repeat with the same name must answer AlreadyApplied."));

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.CreateServerAsync"/> repeatedly with one context and asserts the promise of that
    /// method: the first call creates the server (or finds the one an earlier attempt created), every later call answers
    /// <see cref="PanelOperationOutcome.AlreadyApplied"/> with the same reference, and no call throws. The caller arranges a
    /// platform that accepts the create (a fresh name, a known plan and image).
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The create to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call, so the test can assert more about it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, created again, or changed the reference.</exception>
    public static Task<ValueResult<VirtualServerInstance, PanelRefusalReason>> AssertCreateIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        VirtualServerCreateContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertCreateIsIdempotentAsync<ValueResult<VirtualServerInstance, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IVirtualServerPlugin.CreateServerAsync),
            () => plugin.CreateServerAsync(context, ct),
            calls,
            result => result.Value?.ProvisioningRef);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.StartServerAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>. The caller arranges a stopped server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The start to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertStartIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        PanelAccountContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPlugin.StartServerAsync), () => plugin.StartServerAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.StopServerAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>. The caller arranges a running server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The stop to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertStopIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        PanelAccountContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPlugin.StopServerAsync), () => plugin.StopServerAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.SuspendServerAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>. The caller arranges an active server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The suspend to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertSuspendIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        PanelSuspendContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPlugin.SuspendServerAsync), () => plugin.SuspendServerAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.UnsuspendServerAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>. The caller arranges a suspended server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The unsuspend to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertUnsuspendIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        PanelAccountContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPlugin.UnsuspendServerAsync), () => plugin.UnsuspendServerAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.TerminateServerAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>: once the server is gone a repeat is a success, never <c>NotFound</c>. The
    /// caller arranges an existing server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The terminate to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertTerminateIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        PanelTerminateContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPlugin.TerminateServerAsync), () => plugin.TerminateServerAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.ChangePlanAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>. The caller arranges a server and a plan the platform knows.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The plan change to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertChangePlanIsIdempotentAsync(
        IVirtualServerPlugin plugin,
        PanelChangePackageContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPlugin.ChangePlanAsync), () => plugin.ChangePlanAsync(context, ct), calls);
    }

    /// <summary>
    /// Asserts how the plugin treats a server the platform does not hold. Start, stop, reboot, suspend, unsuspend, change
    /// plan, rebuild and root password reset answer <c>NotFound</c>; the console and usage answer <c>NotFound</c> or
    /// <c>NotSupported</c>; terminate answers only <c>AlreadyApplied</c>, because a server that is not there
    /// is already terminated and nothing was deleted now. No call throws. The caller arranges a platform that holds no server under the reference in
    /// <paramref name="unknownServer"/>.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="unknownServer">The platform and a reference it does not know.</param>
    /// <param name="plan">A plan the platform knows, for the plan change.</param>
    /// <param name="imageId">An image id the platform knows, for the rebuild.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when every check passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/>, <paramref name="unknownServer"/>, <paramref name="plan"/> or <paramref name="imageId"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/> or answered an outcome the promise does not allow.</exception>
    public static async Task AssertUnknownServerIsNotFoundAsync(
        IVirtualServerPlugin plugin,
        PanelAccountContext unknownServer,
        PanelPackage plan,
        string imageId,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(unknownServer);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(imageId);

        var server = unknownServer.Server;
        var service = unknownServer.Service;

        await ExpectActionAsync(nameof(IVirtualServerPlugin.StartServerAsync), () => plugin.StartServerAsync(unknownServer, ct), PanelOperationOutcome.NotFound);
        await ExpectActionAsync(nameof(IVirtualServerPlugin.StopServerAsync), () => plugin.StopServerAsync(unknownServer, ct), PanelOperationOutcome.NotFound);
        await ExpectActionAsync(nameof(IVirtualServerPlugin.RebootServerAsync), () => plugin.RebootServerAsync(unknownServer, ct), PanelOperationOutcome.NotFound);
        await ExpectActionAsync(nameof(IVirtualServerPlugin.UnsuspendServerAsync), () => plugin.UnsuspendServerAsync(unknownServer, ct), PanelOperationOutcome.NotFound);
        await ExpectActionAsync(
            nameof(IVirtualServerPlugin.SuspendServerAsync),
            () => plugin.SuspendServerAsync(new PanelSuspendContext(server, service, ContractChecks.UnknownTargetActionReason), ct),
            PanelOperationOutcome.NotFound);
        await ExpectActionAsync(
            nameof(IVirtualServerPlugin.ChangePlanAsync),
            () => plugin.ChangePlanAsync(new PanelChangePackageContext(server, service, plan), ct),
            PanelOperationOutcome.NotFound);
        await ExpectActionAsync(
            nameof(IVirtualServerPlugin.TerminateServerAsync),
            () => plugin.TerminateServerAsync(new PanelTerminateContext(server, service, ContractChecks.UnknownTargetActionReason), ct),
            PanelOperationOutcome.AlreadyApplied);
        await ExpectDataAsync(
            nameof(IVirtualServerPlugin.RebuildServerAsync),
            () => plugin.RebuildServerAsync(new VirtualServerRebuildContext(server, service, imageId, CheckPassword), ct),
            PanelOperationOutcome.NotFound);
        await ExpectDataAsync(
            nameof(IVirtualServerPlugin.ResetRootPasswordAsync),
            () => plugin.ResetRootPasswordAsync(new PanelChangePasswordContext(server, service, CheckPassword), ct),
            PanelOperationOutcome.NotFound);
        await ExpectDataAsync(
            nameof(IVirtualServerPlugin.CreateConsoleSessionAsync),
            () => plugin.CreateConsoleSessionAsync(unknownServer, ct),
            PanelOperationOutcome.NotFound,
            PanelOperationOutcome.NotSupported);
        await ExpectDataAsync(
            nameof(IVirtualServerPlugin.GetServerUsageAsync),
            () => plugin.GetServerUsageAsync(unknownServer, ct),
            PanelOperationOutcome.NotFound,
            PanelOperationOutcome.NotSupported);
    }

    /// <summary>
    /// Lists the images and the plans and asserts that both catalogues are well formed: each call succeeds with a list (or is not supported, and then has no entries to check), every entry has
    /// an id or a name and a display name, and no id or name appears twice. The caller arranges a platform that lists.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The platform to list.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when both listings passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, answered an outcome that does not fit, succeeded without a list, or returned a malformed or repeated entry.</exception>
    public static async Task AssertCatalogIsWellFormedAsync(
        IVirtualServerPlugin plugin,
        VirtualServerCatalogContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        var images = await ReadCatalogAsync(nameof(IVirtualServerPlugin.ListImagesAsync), () => plugin.ListImagesAsync(context, ct));
        var imageIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var image in images)
        {
            if (image is null || string.IsNullOrWhiteSpace(image.Id) || string.IsNullOrWhiteSpace(image.Name))
            {
                throw new PluginContractViolationException($"{nameof(IVirtualServerPlugin.ListImagesAsync)} returned an image without an Id or a Name.");
            }

            if (!imageIds.Add(image.Id))
            {
                throw new PluginContractViolationException($"{nameof(IVirtualServerPlugin.ListImagesAsync)} returned an image id twice. Each image must be listed once.");
            }
        }

        var plans = await ReadCatalogAsync(nameof(IVirtualServerPlugin.ListPlansAsync), () => plugin.ListPlansAsync(context, ct));
        var planNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var plan in plans)
        {
            if (plan is null || string.IsNullOrWhiteSpace(plan.Name))
            {
                throw new PluginContractViolationException($"{nameof(IVirtualServerPlugin.ListPlansAsync)} returned a plan without a Name.");
            }

            if (!planNames.Add(plan.Name))
            {
                throw new PluginContractViolationException($"{nameof(IVirtualServerPlugin.ListPlansAsync)} returned a plan name twice. Each plan must be listed once.");
            }
        }
    }

    /// <summary>
    /// Lists the locations and the plans and asserts that the location catalogue is well formed: the call succeeds with a list
    /// (or is not supported, and then has no entries to check), every location has an id and a name, no id appears twice, a
    /// country code is two upper case letters, and every plan a location names is a plan
    /// <see cref="IVirtualServerPlugin.ListPlansAsync"/> lists. The caller arranges a platform that lists.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The platform to list.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the listing passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, answered an outcome that does not fit, succeeded without a list, or returned a malformed or repeated entry or a plan that is not listed.</exception>
    public static async Task AssertLocationsAreWellFormedAsync(
        IVirtualServerLocationPlugin plugin,
        VirtualServerCatalogContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        const string operation = nameof(IVirtualServerLocationPlugin.ListLocationsAsync);
        var locations = await ReadCatalogAsync(operation, () => plugin.ListLocationsAsync(context, ct));
        if (locations.Count == 0)
        {
            return;
        }

        var plans = await ReadCatalogAsync(nameof(IVirtualServerPlugin.ListPlansAsync), () => plugin.ListPlansAsync(context, ct));
        var planNames = new HashSet<string>(plans.Where(plan => plan is not null).Select(plan => plan.Name), StringComparer.Ordinal);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var location in locations)
        {
            if (location is null || string.IsNullOrWhiteSpace(location.Id) || string.IsNullOrWhiteSpace(location.Name))
            {
                throw new PluginContractViolationException($"{operation} returned a location without an Id or a Name.");
            }

            if (!ids.Add(location.Id))
            {
                throw new PluginContractViolationException($"{operation} returned a location id twice. Each location must be listed once.");
            }

            if (location.CountryCode is not null && !IsCountryCode(location.CountryCode))
            {
                throw new PluginContractViolationException($"{operation} returned a CountryCode that is not two upper case letters.");
            }

            if (location.AvailablePlans is not null && location.AvailablePlans.Any(name => name is null || !planNames.Contains(name)))
            {
                throw new PluginContractViolationException($"{operation} returned a location with a plan that {nameof(IVirtualServerPlugin.ListPlansAsync)} does not list.");
            }
        }
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.StartServerAsync"/> on a server the host has suspended and asserts that the
    /// plugin refuses with <see cref="PanelRefusalReason.AccessDenied"/>: a suspended server is not started. The caller
    /// arranges a suspended server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="suspendedServer">The platform and a server that is suspended.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="suspendedServer"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, or answered anything but a refusal with <see cref="PanelRefusalReason.AccessDenied"/>.</exception>
    public static async Task AssertSuspendedServerIsNotStartedAsync(
        IVirtualServerPlugin plugin,
        PanelAccountContext suspendedServer,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(suspendedServer);

        const string operation = nameof(IVirtualServerPlugin.StartServerAsync);
        var result = await Checks.CallAsync(operation, 1, () => plugin.StartServerAsync(suspendedServer, ct));
        Checks.CheckShape(operation, 1, result.Outcome, result.Reason, PanelOperationOutcome.Refused);

        if (result.Outcome != PanelOperationOutcome.Refused || result.Reason != PanelRefusalReason.AccessDenied)
        {
            throw new PluginContractViolationException($"{operation} answered {result.Outcome} for a suspended server; it must refuse with AccessDenied.");
        }
    }

    /// <summary>
    /// Asserts that the reads of a server the platform holds answer a value: the usage figures and the console address. A
    /// read that succeeds without a value is a broken promise, and so is any outcome but <c>Succeeded</c>, except that the
    /// usage and the console may be <c>NotSupported</c>, as the interface allows. The caller arranges a platform that holds the server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="knownServer">The platform and a server it holds.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when every check passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="knownServer"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, answered an outcome that does not fit, or succeeded without a value.</exception>
    public static async Task AssertReadsAnswerValuesAsync(
        IVirtualServerPlugin plugin,
        PanelAccountContext knownServer,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(knownServer);

        await Checks.AssertReadAnswersValueAsync<ValueResult<VirtualServerUsage, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IVirtualServerPlugin.GetServerUsageAsync),
            () => plugin.GetServerUsageAsync(knownServer, ct),
            true);
        await Checks.AssertReadAnswersValueAsync<ValueResult<VirtualServerConsole, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IVirtualServerPlugin.CreateConsoleSessionAsync),
            () => plugin.CreateConsoleSessionAsync(knownServer, ct),
            true);
    }

    /// <summary>
    /// Follows <see cref="PanelAccountListResult.NextCursor"/> of <see cref="IVirtualServerListPlugin.ListServersAsync"/> from
    /// the first page to the last and asserts that the listing is well formed: every page succeeds, every server has a
    /// reference and a defined status, no reference appears twice, and the cursor moves on. The caller arranges a platform
    /// with several servers, and with <paramref name="maxPages"/> small enough to be reached only by a loop.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="server">The platform to list.</param>
    /// <param name="maxPages">The most pages to follow before the listing counts as a loop; at least 1.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Every server of every page, in the order the plugin returned them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="server"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxPages"/> is less than 1.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, did not succeed, returned a malformed or repeated server, or kept returning cursors past <paramref name="maxPages"/>.</exception>
    public static Task<IReadOnlyList<PanelAccount>> AssertListServersIsCompleteAsync(
        IVirtualServerListPlugin plugin,
        PanelServerConnection server,
        int maxPages = 1000,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(server);

        return Checks.AssertListIsCompleteAsync(
            nameof(IVirtualServerListPlugin.ListServersAsync),
            cursor => plugin.ListServersAsync(new PanelListAccountsContext(server, cursor), ct),
            maxPages);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.TestServerConnectionAsync"/> and asserts that it answers instead of throwing,
    /// whatever the platform: an unreachable or refusing platform is an outcome. The caller arranges the platform
    /// (reachable, wrong credentials, nothing listening) and compares the returned outcome with what it arranged.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The platform to test.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result, so the test can assert the outcome it arranged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">
    /// The call threw, answered <see langword="null"/>, answered an outcome that is not defined, a negative count, or a
    /// version or count together with an outcome other than <see cref="PanelConnectionOutcome.Connected"/>.
    /// </exception>
    public static Task<PanelConnectionTestResult> AssertTestConnectionAnswersAsync(
        IVirtualServerPlugin plugin,
        PanelTestConnectionContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertTestConnectionAnswersAsync(nameof(IVirtualServerPlugin.TestServerConnectionAsync), () => plugin.TestServerConnectionAsync(context, ct));
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerSnapshotPlugin.CreateSnapshotAsync"/> repeatedly with one context and asserts that every
    /// call answers <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>: a repeat with the same name never makes a second
    /// snapshot and never fails. The caller arranges a server that accepts the snapshot.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The snapshot to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>.</exception>
    public static Task<PanelActionResult> AssertCreateSnapshotIsIdempotentAsync(
        IVirtualServerSnapshotPlugin plugin,
        VirtualServerRestorePointCreateContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerSnapshotPlugin.CreateSnapshotAsync), () => plugin.CreateSnapshotAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerSnapshotPlugin.DeleteSnapshotAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>: once the snapshot is gone a repeat is a success, never
    /// <c>NotFound</c>. The caller arranges an existing snapshot.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The delete to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>.</exception>
    public static Task<PanelActionResult> AssertDeleteSnapshotIsIdempotentAsync(
        IVirtualServerSnapshotPlugin plugin,
        VirtualServerRestorePointContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerSnapshotPlugin.DeleteSnapshotAsync), () => plugin.DeleteSnapshotAsync(context, ct), calls);
    }

    /// <summary>
    /// Lists the snapshots of a server and asserts that the listing is well formed: the call succeeds with a list (or is not
    /// supported, and then has no entries to check), every snapshot has an id and a name, no size is negative and no id appears
    /// twice. The caller arranges a platform that holds the server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="knownServer">The platform and a server it holds.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The snapshots the plugin listed, or an empty list when it does not support them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="knownServer"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered an outcome that does not fit, succeeded without a list, or returned a malformed or repeated entry.</exception>
    public static async Task<IReadOnlyList<VirtualServerRestorePoint>> AssertSnapshotsAreWellFormedAsync(
        IVirtualServerSnapshotPlugin plugin,
        PanelAccountContext knownServer,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(knownServer);

        const string operation = nameof(IVirtualServerSnapshotPlugin.ListSnapshotsAsync);
        var snapshots = await ReadCatalogAsync(operation, () => plugin.ListSnapshotsAsync(knownServer, ct));
        CheckRestorePoints(operation, snapshots);

        return snapshots;
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerBackupPlugin.CreateBackupAsync"/> repeatedly with one context and asserts that every call
    /// answers <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>: a repeat with the same name never makes a second
    /// backup and never fails. The caller arranges a server that accepts the backup.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The backup to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>.</exception>
    public static Task<PanelActionResult> AssertCreateBackupIsIdempotentAsync(
        IVirtualServerBackupPlugin plugin,
        VirtualServerRestorePointCreateContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerBackupPlugin.CreateBackupAsync), () => plugin.CreateBackupAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerBackupPlugin.DeleteBackupAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>: once the backup is gone a repeat is a success, never
    /// <c>NotFound</c>. The caller arranges an existing backup.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The delete to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>.</exception>
    public static Task<PanelActionResult> AssertDeleteBackupIsIdempotentAsync(
        IVirtualServerBackupPlugin plugin,
        VirtualServerRestorePointContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerBackupPlugin.DeleteBackupAsync), () => plugin.DeleteBackupAsync(context, ct), calls);
    }

    /// <summary>
    /// Lists the backups of a server and asserts that the listing is well formed: the call succeeds with a list (or is not
    /// supported, and then has no entries to check), every backup has an id and a name, no size is negative and no id appears
    /// twice. The caller arranges a platform that holds the server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="knownServer">The platform and a server it holds.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The backups the plugin listed, or an empty list when it does not support them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="knownServer"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered an outcome that does not fit, succeeded without a list, or returned a malformed or repeated entry.</exception>
    public static async Task<IReadOnlyList<VirtualServerRestorePoint>> AssertBackupsAreWellFormedAsync(
        IVirtualServerBackupPlugin plugin,
        PanelAccountContext knownServer,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(knownServer);

        const string operation = nameof(IVirtualServerBackupPlugin.ListBackupsAsync);
        var backups = await ReadCatalogAsync(operation, () => plugin.ListBackupsAsync(knownServer, ct));
        CheckRestorePoints(operation, backups);

        return backups;
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerFirewallPlugin.SetFirewallRulesAsync"/> repeatedly with one set of rules and asserts that
    /// every call answers <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>: a set the server already has is a success.
    /// The caller arranges a server and a set of rules the platform accepts.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The set of rules to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>.</exception>
    public static Task<PanelActionResult> AssertSetFirewallRulesIsIdempotentAsync(
        IVirtualServerFirewallPlugin plugin,
        VirtualServerFirewallContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerFirewallPlugin.SetFirewallRulesAsync), () => plugin.SetFirewallRulesAsync(context, ct), calls);
    }

    /// <summary>
    /// Reads the firewall rules of a server and asserts that they are well formed: the call succeeds with a list (or is not
    /// supported, and then has no rules to check), and every rule has defined values, ports only for TCP and UDP, ports between 1
    /// and 65535, and a range that does not run backwards. The caller arranges a platform that holds the server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="knownServer">The platform and a server it holds.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The rules the plugin read, or an empty list when it does not support the firewall.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="knownServer"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered an outcome that does not fit, succeeded without a list, or returned a malformed rule.</exception>
    public static async Task<IReadOnlyList<VirtualServerFirewallRule>> AssertFirewallRulesAreWellFormedAsync(
        IVirtualServerFirewallPlugin plugin,
        PanelAccountContext knownServer,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(knownServer);

        const string operation = nameof(IVirtualServerFirewallPlugin.GetFirewallRulesAsync);
        var rules = await ReadCatalogAsync(operation, () => plugin.GetFirewallRulesAsync(knownServer, ct));
        foreach (var rule in rules)
        {
            CheckFirewallRule(operation, rule);
        }

        return rules;
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.CreateServerAsync"/> for a server the platform already holds, whose generated
    /// password an earlier create answered and the host lost, and asserts the promise of a lost password: the answer is
    /// <see cref="PanelOperationOutcome.AlreadyApplied"/> with a reference, <see cref="VirtualServerInstance.PasswordUnknown"/>
    /// set and no <see cref="VirtualServerInstance.GeneratedPassword"/>. The caller arranges a platform that holds such a server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The create to repeat.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The instance the plugin answered, so the test can assert more about it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered anything but <c>AlreadyApplied</c> with an instance, did not set <c>PasswordUnknown</c>, or answered a password next to it.</exception>
    public static async Task<VirtualServerInstance> AssertLostPasswordIsReportedAsync(
        IVirtualServerPlugin plugin,
        VirtualServerCreateContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        const string operation = nameof(IVirtualServerPlugin.CreateServerAsync);
        var result = await Checks.CallAsync(operation, 1, () => plugin.CreateServerAsync(context, ct));
        Checks.CheckShape(operation, 1, result.Outcome, result.Reason, PanelOperationOutcome.Refused);

        if (result.Outcome != PanelOperationOutcome.AlreadyApplied || result.Value is not { } instance)
        {
            throw new PluginContractViolationException($"{operation} answered {result.Outcome} for a server whose generated password was lost; it must answer AlreadyApplied with the server.");
        }

        if (!instance.PasswordUnknown)
        {
            throw new PluginContractViolationException($"{operation} did not set PasswordUnknown for a server whose generated password was lost; the host would show no password and offer no reset.");
        }

        if (instance.GeneratedPassword is not null)
        {
            throw new PluginContractViolationException($"{operation} answered a GeneratedPassword together with PasswordUnknown; a lost password cannot be answered again.");
        }

        return instance;
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPlugin.CreateServerAsync"/> once with an SSH key and asserts the promise of a plugin that
    /// declares <see cref="Manifest.PluginCapabilities.VirtualServerSshKeyRequired"/>: the answer is
    /// <see cref="PanelOperationOutcome.Succeeded"/> or <see cref="PanelOperationOutcome.AlreadyApplied"/> with a reference,
    /// <see cref="VirtualServerInstance.SshKeyOnly"/> set, no <see cref="VirtualServerInstance.GeneratedPassword"/> and no
    /// <see cref="VirtualServerInstance.PasswordUnknown"/>, so the host never shows a root password that does not exist.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The create to send; its <see cref="VirtualServerCreateContext.SshPublicKey"/> is not empty.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The instance the plugin answered, so the test can assert more about it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="context"/> carries no SSH key.</exception>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered no instance, did not set <c>SshKeyOnly</c>, or answered a password or <c>PasswordUnknown</c> next to it.</exception>
    public static async Task<VirtualServerInstance> AssertSshKeyOnlyIsReportedAsync(
        IVirtualServerPlugin plugin,
        VirtualServerCreateContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);
        if (string.IsNullOrWhiteSpace(context.SshPublicKey))
        {
            throw new ArgumentException("The create must carry an SSH key.", nameof(context));
        }

        const string operation = nameof(IVirtualServerPlugin.CreateServerAsync);
        var result = await Checks.CallAsync(operation, 1, () => plugin.CreateServerAsync(context, ct));
        Checks.CheckShape(operation, 1, result.Outcome, result.Reason, PanelOperationOutcome.Refused);

        if (result.Outcome is not (PanelOperationOutcome.Succeeded or PanelOperationOutcome.AlreadyApplied) || result.Value is not { } instance)
        {
            throw new PluginContractViolationException($"{operation} answered {result.Outcome} for a create with an SSH key; it must answer Succeeded or AlreadyApplied with the server.");
        }

        if (!instance.SshKeyOnly)
        {
            throw new PluginContractViolationException($"{operation} did not set SshKeyOnly; the host would believe the requested root password was applied.");
        }

        if (instance.GeneratedPassword is not null || instance.PasswordUnknown)
        {
            throw new PluginContractViolationException($"{operation} answered a root password or PasswordUnknown together with SshKeyOnly; a server without a root password has neither.");
        }

        return instance;
    }

    /// <summary>
    /// Asserts that a console session a plugin answered is well formed: an absolute <c>http</c>, <c>https</c>, <c>ws</c> or
    /// <c>wss</c> <see cref="VirtualServerConsole.Url"/>, or an empty one next to an <see cref="VirtualServerConsole.Endpoint"/>
    /// whose protocol is set, whose host is not empty and whose port is from 1 to 65535. The message never repeats the address
    /// or the password.
    /// </summary>
    /// <param name="console">The console to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="console"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The console has neither form, or a malformed one.</exception>
    public static void AssertConsoleIsWellFormed(VirtualServerConsole console)
    {
        ArgumentNullException.ThrowIfNull(console);
        const string operation = nameof(IVirtualServerPlugin.CreateConsoleSessionAsync);

        if (string.IsNullOrEmpty(console.Url))
        {
            if (console.Endpoint is null)
            {
                throw new PluginContractViolationException($"{operation} answered a console with neither an address nor an endpoint.");
            }
        }
        else if (!Uri.TryCreate(console.Url, UriKind.Absolute, out var url)
            || url.Scheme is not ("http" or "https" or "ws" or "wss"))
        {
            throw new PluginContractViolationException($"{operation} answered a console address that is not an absolute http, https, ws or wss address.");
        }

        if (console.Endpoint is { } endpoint)
        {
            if (!Enum.IsDefined(endpoint.Protocol) || endpoint.Protocol == VirtualServerConsoleProtocol.Unknown)
            {
                throw new PluginContractViolationException($"{operation} answered a console endpoint without a protocol.");
            }

            if (string.IsNullOrWhiteSpace(endpoint.Host) || endpoint.Port is < 1 or > 65535)
            {
                throw new PluginContractViolationException($"{operation} answered a console endpoint without a host or with a port outside 1 to 65535.");
            }
        }
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerPowerOffPlugin.PowerOffServerAsync"/> repeatedly and asserts that every call answers
    /// <c>Succeeded</c> or <c>AlreadyApplied</c>. The caller arranges a running server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The power off to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered anything but <c>Succeeded</c> or <c>AlreadyApplied</c>.</exception>
    public static Task<PanelActionResult> AssertPowerOffIsIdempotentAsync(
        IVirtualServerPowerOffPlugin plugin,
        PanelAccountContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IVirtualServerPowerOffPlugin.PowerOffServerAsync), () => plugin.PowerOffServerAsync(context, ct), calls);
    }

    /// <summary>
    /// Calls <see cref="IVirtualServerScheduledTerminatePlugin.TerminateOrScheduleServerAsync"/> repeatedly and asserts the
    /// promise of a scheduled terminate: every call answers <c>Succeeded</c> or <c>AlreadyApplied</c> with a termination, every
    /// repeat answers <c>AlreadyApplied</c>, and every answer carries the removal date of the first one. The caller arranges an
    /// existing server.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The terminate to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The termination of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, answered no termination or another outcome, a repeat did not answer <c>AlreadyApplied</c>, or the date changed.</exception>
    public static async Task<VirtualServerTermination> AssertScheduledTerminateIsIdempotentAsync(
        IVirtualServerScheduledTerminatePlugin plugin,
        PanelTerminateContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentOutOfRangeException.ThrowIfLessThan(calls, 2);

        const string operation = nameof(IVirtualServerScheduledTerminatePlugin.TerminateOrScheduleServerAsync);
        VirtualServerTermination? first = null;
        for (var call = 1; call <= calls; call++)
        {
            var result = await Checks.CallAsync(operation, call, () => plugin.TerminateOrScheduleServerAsync(context, ct));
            Checks.CheckShape(operation, call, result.Outcome, result.Reason, PanelOperationOutcome.Refused);

            if (result.Outcome is not (PanelOperationOutcome.Succeeded or PanelOperationOutcome.AlreadyApplied) || result.Value is not { } termination)
            {
                throw new PluginContractViolationException($"{operation} call {call} answered {result.Outcome}; it must answer Succeeded or AlreadyApplied with the termination.");
            }

            if (first is null)
            {
                first = termination;
                continue;
            }

            if (result.Outcome != PanelOperationOutcome.AlreadyApplied)
            {
                throw new PluginContractViolationException($"{operation} call {call} answered {result.Outcome}; a repeat must answer AlreadyApplied, or the host would believe the server was terminated twice.");
            }

            if (termination.RemovalScheduledAt != first.RemovalScheduledAt)
            {
                throw new PluginContractViolationException($"{operation} call {call} answered another removal date than the first call.");
            }
        }

        return first!;
    }

    /// <summary>
    /// Asserts that the printed form of a result, a context or any other object the plugin produced contains none of the
    /// given secrets. Pass the values the test fed in (the token, the root password) and what the test knows the plugin must
    /// not echo; the check reads <c>ToString</c>, which is what a log line or an exception message would show.
    /// </summary>
    /// <param name="value">The object to print.</param>
    /// <param name="secrets">The secret values that must not appear. A <see langword="null"/> or empty value is skipped.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="secrets"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The printed form contains one of the secrets. The message does not repeat it.</exception>
    public static void AssertHidesSecrets(object value, params string?[] secrets)
    {
        Checks.AssertHidesSecrets(value, secrets);
    }

    /// <summary>Calls an action once on the unknown server and asserts that its outcome is one of the allowed ones.</summary>
    /// <param name="operation">The operation's name, for the message.</param>
    /// <param name="invoke">The call.</param>
    /// <param name="allowed">The outcomes the promise allows.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/> or answered an outcome that is not allowed.</exception>
    private static Task ExpectActionAsync(string operation, Func<Task<PanelActionResult>> invoke, params PanelOperationOutcome[] allowed)
    {
        return Checks.ExpectAsync<PanelActionResult, PanelRefusalReason>(operation, invoke, allowed);
    }

    /// <summary>Calls a value operation once on the unknown server and asserts that its outcome is one of the allowed ones.</summary>
    /// <typeparam name="T">The value the operation answers.</typeparam>
    /// <param name="operation">The operation's name, for the message.</param>
    /// <param name="invoke">The call.</param>
    /// <param name="allowed">The outcomes the promise allows.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/> or answered an outcome that is not allowed.</exception>
    private static Task ExpectDataAsync<T>(string operation, Func<Task<ValueResult<T, PanelRefusalReason>>> invoke, params PanelOperationOutcome[] allowed)
        where T : class
    {
        return Checks.ExpectAsync<ValueResult<T, PanelRefusalReason>, PanelRefusalReason>(operation, invoke, allowed);
    }

    /// <summary>
    /// Calls a catalogue operation once and asserts that it answers a list, or is not supported. The caller then checks the
    /// entries; a platform that lacks the catalogue has none to check.
    /// </summary>
    /// <typeparam name="T">The entry type of the catalogue.</typeparam>
    /// <param name="operation">The operation's name, for the message.</param>
    /// <param name="invoke">The call.</param>
    /// <returns>The entries the plugin listed, or an empty list when it does not support the catalogue.</returns>
    /// <exception cref="PluginContractViolationException">The call threw, answered <see langword="null"/>, answered an outcome that does not fit, or succeeded without a list.</exception>
    private static async Task<IReadOnlyList<T>> ReadCatalogAsync<T>(string operation, Func<Task<ValueResult<IReadOnlyList<T>, PanelRefusalReason>>> invoke)
    {
        var result = await Checks.AssertReadAnswersValueAsync<ValueResult<IReadOnlyList<T>, PanelRefusalReason>, PanelRefusalReason>(operation, invoke, true);

        return result.Value ?? [];
    }

    /// <summary>Tells whether a value is an ISO 3166-1 alpha-2 code in upper case: exactly two ASCII letters A to Z.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true"/> for two upper case ASCII letters.</returns>
    private static bool IsCountryCode(string value) => value.Length == 2 && value.All(c => c is >= 'A' and <= 'Z');

    /// <summary>Asserts that the entries of a snapshot or backup listing are well formed: each has an id and a name, no size is negative and no id repeats.</summary>
    /// <param name="operation">The operation's name, for the message.</param>
    /// <param name="restorePoints">The entries the plugin listed.</param>
    /// <exception cref="PluginContractViolationException">An entry has no id or name, a negative size, or an id that appeared before.</exception>
    private static void CheckRestorePoints(string operation, IReadOnlyList<VirtualServerRestorePoint> restorePoints)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var restorePoint in restorePoints)
        {
            if (restorePoint is null || string.IsNullOrWhiteSpace(restorePoint.Id) || string.IsNullOrWhiteSpace(restorePoint.Name))
            {
                throw new PluginContractViolationException($"{operation} returned an entry without an Id or a Name.");
            }

            if (restorePoint.SizeBytes is < 0)
            {
                throw new PluginContractViolationException($"{operation} returned an entry with a negative SizeBytes.");
            }

            if (!ids.Add(restorePoint.Id))
            {
                throw new PluginContractViolationException($"{operation} returned an id twice. Each entry must be listed once.");
            }
        }
    }

    /// <summary>Asserts that one firewall rule is valid as <see cref="VirtualServerFirewallRule"/> describes: defined values, ports only for TCP and UDP, ports between 1 and 65535 and a range that does not run backwards.</summary>
    /// <param name="operation">The operation's name, for the message.</param>
    /// <param name="rule">The rule the plugin read.</param>
    /// <exception cref="PluginContractViolationException">The rule is <see langword="null"/>, has a value that is not defined, or has ports that do not fit its protocol.</exception>
    private static void CheckFirewallRule(string operation, VirtualServerFirewallRule rule)
    {
        if (rule is null
            || !Enum.IsDefined(rule.Direction)
            || !Enum.IsDefined(rule.Action)
            || !Enum.IsDefined(rule.Protocol))
        {
            throw new PluginContractViolationException($"{operation} returned a rule that is missing or has a Direction, an Action or a Protocol that is not defined.");
        }

        var hasPorts = rule.PortFrom is not null || rule.PortTo is not null;
        var carriesPorts = rule.Protocol is VirtualServerFirewallProtocol.Tcp or VirtualServerFirewallProtocol.Udp;
        if (hasPorts && !carriesPorts)
        {
            throw new PluginContractViolationException($"{operation} returned a {rule.Protocol} rule with ports; only TCP and UDP have them.");
        }

        if (rule.PortTo is not null && rule.PortFrom is null)
        {
            throw new PluginContractViolationException($"{operation} returned a rule with PortTo and no PortFrom.");
        }

        var portOutOfRange = rule.PortFrom is < 1 or > 65535 || rule.PortTo is < 1 or > 65535;
        if (portOutOfRange || rule.PortTo < rule.PortFrom)
        {
            throw new PluginContractViolationException($"{operation} returned a rule with a port outside 1 to 65535 or a range that runs backwards.");
        }
    }
}
