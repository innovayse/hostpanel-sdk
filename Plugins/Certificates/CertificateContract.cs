using System.Text.RegularExpressions;
using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;
using Hostpanel.Sdk.Plugins.StoredCredentials;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// Checks a plugin author runs in the plugin's own tests to prove it keeps the promises of
/// <see cref="IProvisioningCertificatePlugin"/> that the compiler cannot see: an order is never bought twice, outcomes instead
/// of exceptions, a well formed catalogue, no private key in a download and no CSR or contact in a printed context. Each check
/// calls the plugin against an authority the test has arranged and throws <see cref="PluginContractViolationException"/>
/// naming the promise that was broken. Nothing here depends on a test framework.
/// </summary>
public static partial class CertificateContract
{
    /// <summary>The checks this contract shares with the other contracts, worded for a certificate authority.</summary>
    private static readonly ContractChecks Checks = new(new ContractWords("order", "an order", "authority", nameof(CertificateOrderState.ProvisioningRef), "the certificate was bought again. A repeat with the same service reference must answer AlreadyApplied."));

    /// <summary>
    /// Calls <see cref="IProvisioningCertificatePlugin.OrderAsync"/> repeatedly with one context and asserts that the first call
    /// orders (or finds the earlier order), every later call answers <see cref="PanelOperationOutcome.AlreadyApplied"/> with the
    /// same reference, and no call throws. The caller arranges an authority that accepts the order.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The order to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, ordered again, or changed the reference.</exception>
    public static Task<ValueResult<CertificateOrderState, PanelRefusalReason>> AssertOrderIsIdempotentAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateOrderContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertCreateIsIdempotentAsync<ValueResult<CertificateOrderState, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.OrderAsync),
            () => plugin.OrderAsync(context, ct),
            calls,
            result => result.Value?.ProvisioningRef);
    }

    /// <summary>Like <see cref="AssertOrderIsIdempotentAsync"/> for <see cref="IProvisioningCertificatePlugin.RenewAsync"/>, keyed by the new order's reference.</summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The renewal to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, ordered again, or changed the reference.</exception>
    public static Task<ValueResult<CertificateOrderState, PanelRefusalReason>> AssertRenewIsIdempotentAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateRenewContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertCreateIsIdempotentAsync<ValueResult<CertificateOrderState, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.RenewAsync),
            () => plugin.RenewAsync(context, ct),
            calls,
            result => result.Value?.ProvisioningRef);
    }

    /// <summary>
    /// Orders once, then asserts that <see cref="IProvisioningCertificatePlugin.FindOrderAsync"/> with the same service
    /// reference answers <c>Succeeded</c> with the same order reference, which is what lets a host recover from a lost answer.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The order.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The order or the find broke a promise, or the find answered another order.</exception>
    public static async Task AssertOrderIsFoundByServiceReferenceAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateOrderContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        var order = await Checks.CallAsync(nameof(IProvisioningCertificatePlugin.OrderAsync), 1, () => plugin.OrderAsync(context, ct));
        Checks.CheckShape(nameof(IProvisioningCertificatePlugin.OrderAsync), 1, order.Outcome, order.Reason, PanelOperationOutcome.Refused);
        if (order.Value is null)
        {
            throw new PluginContractViolationException($"{nameof(IProvisioningCertificatePlugin.OrderAsync)} answered {order.Outcome}; the caller must arrange an order the authority accepts.");
        }

        var found = await Checks.AssertReadAnswersValueAsync<ValueResult<CertificateOrderState, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.FindOrderAsync),
            () => plugin.FindOrderAsync(new CertificateFindContext(context.Server, context.ServiceReference), ct),
            mayBeUnsupported: false);
        if (!string.Equals(found.Value!.ProvisioningRef, order.Value.ProvisioningRef, StringComparison.Ordinal))
        {
            throw new PluginContractViolationException($"{nameof(IProvisioningCertificatePlugin.FindOrderAsync)} answered a different order than {nameof(IProvisioningCertificatePlugin.OrderAsync)} placed under the same service reference.");
        }
    }

    /// <summary>
    /// Asserts that an unknown service reference is <c>NotFound</c> for <see cref="IProvisioningCertificatePlugin.FindOrderAsync"/>,
    /// and that an unknown order is <c>NotFound</c> for the status and the download, and <c>AlreadyApplied</c> or <c>NotFound</c>
    /// for a cancel. No call throws. The caller arranges an authority that holds nothing under the references.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="server">The authority account.</param>
    /// <param name="unknownServiceReference">A service reference no order was placed under.</param>
    /// <param name="unknownOrder">A service whose provisioning reference the authority does not hold.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw or answered an outcome that is not allowed.</exception>
    public static async Task AssertUnknownOrderIsNotFoundAsync(
        IProvisioningCertificatePlugin plugin,
        PanelServerConnection server,
        string unknownServiceReference,
        PanelService unknownOrder,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(unknownServiceReference);
        ArgumentNullException.ThrowIfNull(unknownOrder);

        var account = new PanelAccountContext(server, unknownOrder);
        await Checks.ExpectAsync<ValueResult<CertificateOrderState, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.FindOrderAsync),
            () => plugin.FindOrderAsync(new CertificateFindContext(server, unknownServiceReference), ct),
            PanelOperationOutcome.NotFound);
        await Checks.ExpectAsync<ValueResult<CertificateOrderState, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.GetStatusAsync),
            () => plugin.GetStatusAsync(account, ct),
            PanelOperationOutcome.NotFound);
        await Checks.ExpectAsync<ValueResult<IssuedCertificate, PanelRefusalReason>, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.DownloadAsync),
            () => plugin.DownloadAsync(account, ct),
            PanelOperationOutcome.NotFound);
        await Checks.ExpectAsync<PanelActionResult, PanelRefusalReason>(
            nameof(IProvisioningCertificatePlugin.CancelAsync),
            () => plugin.CancelAsync(new CertificateActionContext(server, unknownOrder, ContractChecks.UnknownTargetActionReason), ct),
            PanelOperationOutcome.AlreadyApplied,
            PanelOperationOutcome.NotFound);
    }

    /// <summary>Calls <see cref="IProvisioningCertificatePlugin.CancelAsync"/> repeatedly and asserts that every call answers <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>. The caller arranges an order that is not issued.</summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The cancel to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered an outcome that does not fit.</exception>
    public static Task<PanelActionResult> AssertCancelIsIdempotentAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateActionContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IProvisioningCertificatePlugin.CancelAsync), () => plugin.CancelAsync(context, ct), calls);
    }

    /// <summary>Calls <see cref="IProvisioningCertificatePlugin.RevokeAsync"/> repeatedly and asserts that every call answers <c>Succeeded</c>, <c>AlreadyApplied</c> or <c>Pending</c>. The caller arranges an issued certificate.</summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The revoke to repeat.</param>
    /// <param name="calls">How many times to call; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the first call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="calls"/> is less than 2.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered an outcome that does not fit.</exception>
    public static Task<PanelActionResult> AssertRevokeIsIdempotentAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateActionContext context,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        return Checks.AssertIsIdempotentAsync<PanelActionResult, PanelRefusalReason>(nameof(IProvisioningCertificatePlugin.RevokeAsync), () => plugin.RevokeAsync(context, ct), calls);
    }

    /// <summary>
    /// Checks <see cref="IProvisioningCertificatePlugin.RevokeAsync"/> against what the plugin's manifest declares. When
    /// <paramref name="revokeDeclared"/> is <see langword="true"/> (the manifest lists <see cref="Manifest.PluginCapabilities.CertificateRevoke"/>)
    /// it runs <see cref="AssertRevokeIsIdempotentAsync"/>; otherwise it calls once and asserts that the plugin answers
    /// <see cref="PanelOperationOutcome.NotSupported"/>, so a host that hides revoke for it never meets a revocation it did not expect.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The revoke to make.</param>
    /// <param name="revokeDeclared">Whether the plugin's manifest lists <see cref="Manifest.PluginCapabilities.CertificateRevoke"/>.</param>
    /// <param name="calls">How many times to call when revoke is declared; at least 2.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A call threw, answered <see langword="null"/>, or answered an outcome that does not fit.</exception>
    public static async Task AssertRevokeMatchesCapabilityAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateActionContext context,
        bool revokeDeclared,
        int calls = 3,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        if (revokeDeclared)
        {
            await AssertRevokeIsIdempotentAsync(plugin, context, calls, ct);
            return;
        }

        const string operation = nameof(IProvisioningCertificatePlugin.RevokeAsync);
        var result = await Checks.CallAsync(operation, 1, () => plugin.RevokeAsync(context, ct));
        if (result.Outcome != PanelOperationOutcome.NotSupported)
        {
            throw new PluginContractViolationException(
                $"{operation} answered {result.Outcome} although the manifest does not declare {Manifest.PluginCapabilities.CertificateRevoke}; it must answer NotSupported, or the manifest must declare it.");
        }
    }

    /// <summary>
    /// Calls <see cref="IProvisioningCertificatePlugin.ListProductsAsync"/> and asserts a well formed catalogue: every product
    /// has an id and a name, is listed once, has defined levels, a non negative SAN maximum, at least one term, terms greater
    /// than 0 and listed once, and a cost and currency that are set together with a currency of three upper case letters.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="context">The authority account.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The products, so the test can assert more about them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="context"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The listing broke one of the rules.</exception>
    public static async Task<IReadOnlyList<CertificateProduct>> AssertCatalogIsWellFormedAsync(
        IProvisioningCertificatePlugin plugin,
        CertificateCatalogContext context,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(context);

        const string operation = nameof(IProvisioningCertificatePlugin.ListProductsAsync);
        var result = await Checks.AssertReadAnswersValueAsync<ValueResult<IReadOnlyList<CertificateProduct>, PanelRefusalReason>, PanelRefusalReason>(
            operation,
            () => plugin.ListProductsAsync(context, ct),
            mayBeUnsupported: false);

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var product in result.Value!)
        {
            if (product is null || string.IsNullOrWhiteSpace(product.Id) || string.IsNullOrWhiteSpace(product.Name))
            {
                throw new PluginContractViolationException($"{operation} returned a product without an Id or a Name.");
            }

            if (!ids.Add(product.Id))
            {
                throw new PluginContractViolationException($"{operation} returned a product id twice. Each product must be listed once.");
            }

            if (!Enum.IsDefined(product.ValidationLevel) || !Enum.IsDefined(product.Coverage))
            {
                throw new PluginContractViolationException($"{operation} returned a product with an undefined validation level or coverage.");
            }

            if (product.MaxSans < 0)
            {
                throw new PluginContractViolationException($"{operation} returned a product with a negative MaxSans.");
            }

            if (product.TermsMonths is null || product.TermsMonths.Count == 0 || product.TermsMonths.Any(term => term <= 0) || product.TermsMonths.Distinct().Count() != product.TermsMonths.Count)
            {
                throw new PluginContractViolationException($"{operation} returned a product whose terms are empty, not positive or listed twice.");
            }

            if ((product.Cost is null) != (product.Currency is null))
            {
                throw new PluginContractViolationException($"{operation} returned a product with a Cost but no Currency, or the reverse.");
            }

            if (product.Cost < 0 || (product.Currency is not null && !CurrencyPattern().IsMatch(product.Currency)))
            {
                throw new PluginContractViolationException($"{operation} returned a product with a negative cost or a currency that is not three upper case letters.");
            }
        }

        return result.Value!;
    }

    /// <summary>
    /// Calls <see cref="IProvisioningCertificatePlugin.GetStatusAsync"/> and asserts that every validation step is defined and
    /// carries the instructions of its method: a <see cref="CertificateDcvMethod.DnsTxt"/> step has both a TXT record name and
    /// value, a <see cref="CertificateDcvMethod.Cname"/> step has both or neither of the CNAME host and target, and no step
    /// carries TXT or CNAME instructions of a method it does not use.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="order">An order the authority holds.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The order state, so the test can assert more about it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="order"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A step broke one of the rules.</exception>
    public static async Task<CertificateOrderState> AssertValidationStepsAreWellFormedAsync(
        IProvisioningCertificatePlugin plugin,
        PanelAccountContext order,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(order);

        const string operation = nameof(IProvisioningCertificatePlugin.GetStatusAsync);
        var result = await Checks.AssertReadAnswersValueAsync<ValueResult<CertificateOrderState, PanelRefusalReason>, PanelRefusalReason>(
            operation,
            () => plugin.GetStatusAsync(order, ct),
            mayBeUnsupported: false);
        var state = result.Value!;

        foreach (var step in state.ValidationSteps ?? [])
        {
            if (step is null || !Enum.IsDefined(step.Status) || (step.Method is { } method && !Enum.IsDefined(method)))
            {
                throw new PluginContractViolationException($"{operation} returned a null validation step, or a step with an undefined status or method.");
            }

            var txtComplete = !string.IsNullOrWhiteSpace(step.TxtRecordName) && !string.IsNullOrWhiteSpace(step.TxtRecordValue);
            var txtAny = step.TxtRecordName is not null || step.TxtRecordValue is not null;
            if (step.Method == CertificateDcvMethod.DnsTxt ? !txtComplete : txtAny)
            {
                throw new PluginContractViolationException($"{operation} returned a DnsTxt step without both a TxtRecordName and a TxtRecordValue, or a TXT record on a step of another method.");
            }

            var cnameComplete = !string.IsNullOrWhiteSpace(step.CnameHost) && !string.IsNullOrWhiteSpace(step.CnameTarget);
            var cnameAny = step.CnameHost is not null || step.CnameTarget is not null;
            if (step.Method == CertificateDcvMethod.Cname ? cnameAny && !cnameComplete : cnameAny)
            {
                throw new PluginContractViolationException($"{operation} returned a Cname step with only one of CnameHost and CnameTarget, or a CNAME record on a step of another method.");
            }
        }

        return state;
    }

    /// <summary>
    /// Calls <see cref="IProvisioningCertificatePlugin.DownloadAsync"/> for an issued certificate and asserts that it answers a
    /// leaf certificate, a serial number and an ordered validity, and no private key anywhere.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="issuedOrder">An order the authority holds as issued.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The certificate.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="issuedOrder"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The download broke one of the rules.</exception>
    public static async Task<IssuedCertificate> AssertDownloadIsWellFormedAsync(
        IProvisioningCertificatePlugin plugin,
        PanelAccountContext issuedOrder,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(issuedOrder);

        const string operation = nameof(IProvisioningCertificatePlugin.DownloadAsync);
        var result = await Checks.AssertReadAnswersValueAsync<ValueResult<IssuedCertificate, PanelRefusalReason>, PanelRefusalReason>(
            operation,
            () => plugin.DownloadAsync(issuedOrder, ct),
            mayBeUnsupported: false);
        var certificate = result.Value!;

        if (ContainsPrivateKey(certificate.CertificatePem) || ContainsPrivateKey(certificate.ChainPem))
        {
            throw new PluginContractViolationException($"{operation} answered a private key. The contract never carries a private key.");
        }

        if (string.IsNullOrWhiteSpace(certificate.CertificatePem) || !certificate.CertificatePem.Contains("-----BEGIN CERTIFICATE-----", StringComparison.Ordinal))
        {
            throw new PluginContractViolationException($"{operation} answered no PEM CERTIFICATE block for the leaf.");
        }

        if (string.IsNullOrWhiteSpace(certificate.SerialNumber) || certificate.NotAfter <= certificate.NotBefore)
        {
            throw new PluginContractViolationException($"{operation} answered no serial number, or a validity that ends before it starts.");
        }

        return certificate;
    }

    /// <summary>
    /// Calls <see cref="IProvisioningCertificatePlugin.DownloadAsync"/> for an order that is not issued and asserts that it
    /// answers <c>Refused</c> with <see cref="PanelRefusalReason.NotIssuedYet"/>.
    /// </summary>
    /// <param name="plugin">The plugin under test.</param>
    /// <param name="pendingOrder">An order the authority holds and has not issued.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the check passed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plugin"/> or <paramref name="pendingOrder"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">The download answered anything else.</exception>
    public static async Task AssertDownloadBeforeIssueIsRefusedAsync(
        IProvisioningCertificatePlugin plugin,
        PanelAccountContext pendingOrder,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(pendingOrder);

        const string operation = nameof(IProvisioningCertificatePlugin.DownloadAsync);
        var result = await Checks.CallAsync(operation, 1, () => plugin.DownloadAsync(pendingOrder, ct));
        Checks.CheckShape(operation, 1, result.Outcome, result.Reason, PanelOperationOutcome.Refused);
        if (result.Outcome != PanelOperationOutcome.Refused || result.Reason != PanelRefusalReason.NotIssuedYet)
        {
            throw new PluginContractViolationException($"{operation} answered {result.Outcome} for an order that is not issued; it must refuse with NotIssuedYet.");
        }
    }

    /// <summary>
    /// Asserts that the printed form of an order, a reissue and a renewal hides the CSR, the approver address and the
    /// organization contact, so a log line of a context never carries them.
    /// </summary>
    /// <param name="order">An order context with a CSR, and an approver address or organization when the test has them.</param>
    /// <exception cref="ArgumentNullException"><paramref name="order"/> is <see langword="null"/>.</exception>
    /// <exception cref="PluginContractViolationException">A printed form contains one of the values.</exception>
    public static void AssertContextsHidePersonalData(CertificateOrderContext order)
    {
        ArgumentNullException.ThrowIfNull(order);

        string?[] hidden =
        [
            order.CsrPem,
            order.Dcv.ApproverEmail,
            order.Organization?.AddressLine,
            order.Organization?.Phone,
            order.Organization?.ContactName,
            order.Organization?.ContactEmail,
            order.Organization?.ContactPhone,
            order.Organization?.GivenName,
            order.Organization?.FamilyName,
            .. (order.Dcv.ApproverEmails?.Values ?? Enumerable.Empty<string>()),
        ];

        Checks.AssertHidesSecrets(order, hidden);
        Checks.AssertHidesSecrets(new CertificateRenewContext(order, "contract-check"), hidden);
        Checks.AssertHidesSecrets(new CertificateReissueContext(order.Server, order.Service, order.CsrPem, order.CommonName, order.Sans, order.Dcv), hidden);
    }

    /// <summary>Tells whether a PEM text holds a private key block of any kind.</summary>
    /// <param name="pem">The text.</param>
    /// <returns><see langword="true"/> when it holds one.</returns>
    private static bool ContainsPrivateKey(string? pem) => pem is not null && pem.Contains("PRIVATE KEY", StringComparison.OrdinalIgnoreCase);

    /// <summary>Three upper case ASCII letters.</summary>
    /// <returns>The pattern.</returns>
    [GeneratedRegex("^[A-Z]{3}$", RegexOptions.CultureInvariant)]
    private static partial Regex CurrencyPattern();
}
