using Hostpanel.Sdk.Plugins.Certificates;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Provisioning;
using Hostpanel.Sdk.Plugins.Results;

namespace Hostpanel.Sdk.Tests.Fakes;

/// <summary>
/// A certificate plugin the test scripts. By default it behaves like an authority that keeps orders by service reference: the
/// first order buys, every repeat finds it, the reads answer fixed values and cancel and revoke are applied once. A script
/// receives the call number of its operation, which starts at 1, and may throw.
/// </summary>
internal sealed class ScriptedCertificatePlugin : IProvisioningCertificatePlugin
{
    /// <summary>The order every default answer carries.</summary>
    public static readonly CertificateOrderState DefaultOrder = new("ord-1", CertificateStatus.Validating, []);

    /// <summary>Counts the calls of each operation, by method name.</summary>
    private readonly CallCounter _calls = new();

    /// <summary>The service references ordered so far.</summary>
    private readonly HashSet<string> _ordered = new(StringComparer.Ordinal);

    /// <summary>Gets or sets what <c>OrderAsync</c> answers; <see langword="null"/> keeps the default.</summary>
    public Func<int, ValueResult<CertificateOrderState, PanelRefusalReason>>? Order { get; set; }

    /// <summary>Gets or sets a value telling whether the authority revokes; <see langword="false"/> makes <c>RevokeAsync</c> answer not supported.</summary>
    public bool SupportsRevoke { get; set; } = true;

    /// <summary>Gets or sets what <c>FindOrderAsync</c> answers; <see langword="null"/> keeps the default.</summary>
    public Func<int, ValueResult<CertificateOrderState, PanelRefusalReason>>? Find { get; set; }

    /// <summary>Gets or sets what <c>ListProductsAsync</c> answers; <see langword="null"/> keeps the default.</summary>
    public Func<int, ValueResult<IReadOnlyList<CertificateProduct>, PanelRefusalReason>>? Products { get; set; }

    /// <summary>Gets or sets what <c>DownloadAsync</c> answers; <see langword="null"/> keeps the default.</summary>
    public Func<int, ValueResult<IssuedCertificate, PanelRefusalReason>>? Download { get; set; }

    /// <summary>Gets or sets what <c>GetStatusAsync</c> answers; <see langword="null"/> keeps the default.</summary>
    public Func<int, ValueResult<CertificateOrderState, PanelRefusalReason>>? Status { get; set; }

    /// <summary>Gets or sets what <c>CancelAsync</c> answers; <see langword="null"/> keeps the default.</summary>
    public Func<int, PanelActionResult>? Cancel { get; set; }

    /// <summary>Gets or sets a value telling whether the authority holds the order of the call; <see langword="false"/> makes reads answer not found.</summary>
    public bool HoldsOrder { get; set; } = true;

    /// <summary>Gets how often an operation was called.</summary>
    /// <param name="operation">The method name.</param>
    /// <returns>The number of calls.</returns>
    public int CallsOf(string operation) => _calls.CallsOf(operation);

    /// <inheritdoc />
    public Task<ValueResult<IReadOnlyList<CertificateProduct>, PanelRefusalReason>> ListProductsAsync(CertificateCatalogContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(ListProductsAsync));
        return Task.FromResult(Products?.Invoke(call)
            ?? ValueResult<IReadOnlyList<CertificateProduct>, PanelRefusalReason>.Done([CertificateFixtures.Product]));
    }

    /// <inheritdoc />
    public Task<ValueResult<CertificateOrderState, PanelRefusalReason>> OrderAsync(CertificateOrderContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(OrderAsync));
        if (Order is not null)
        {
            return Task.FromResult(Order(call));
        }

        return Task.FromResult(_ordered.Add(context.ServiceReference)
            ? ValueResult<CertificateOrderState, PanelRefusalReason>.Done(DefaultOrder)
            : ValueResult<CertificateOrderState, PanelRefusalReason>.AlreadyDone(DefaultOrder));
    }

    /// <inheritdoc />
    public Task<ValueResult<CertificateOrderState, PanelRefusalReason>> FindOrderAsync(CertificateFindContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(FindOrderAsync));
        if (Find is not null)
        {
            return Task.FromResult(Find(call));
        }

        return Task.FromResult(_ordered.Contains(context.ServiceReference)
            ? ValueResult<CertificateOrderState, PanelRefusalReason>.Done(DefaultOrder)
            : ValueResult<CertificateOrderState, PanelRefusalReason>.NotFound());
    }

    /// <inheritdoc />
    public Task<ValueResult<CertificateOrderState, PanelRefusalReason>> GetStatusAsync(PanelAccountContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(GetStatusAsync));
        if (Status is not null)
        {
            return Task.FromResult(Status(call));
        }

        return Task.FromResult(HoldsOrder
            ? ValueResult<CertificateOrderState, PanelRefusalReason>.Done(DefaultOrder)
            : ValueResult<CertificateOrderState, PanelRefusalReason>.NotFound());
    }

    /// <inheritdoc />
    public Task<ValueResult<IssuedCertificate, PanelRefusalReason>> DownloadAsync(PanelAccountContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(DownloadAsync));
        if (Download is not null)
        {
            return Task.FromResult(Download(call));
        }

        return Task.FromResult(HoldsOrder
            ? ValueResult<IssuedCertificate, PanelRefusalReason>.Done(CertificateFixtures.Issued)
            : ValueResult<IssuedCertificate, PanelRefusalReason>.NotFound());
    }

    /// <inheritdoc />
    public Task<ValueResult<CertificateOrderState, PanelRefusalReason>> ReissueAsync(CertificateReissueContext context, CancellationToken ct)
    {
        _calls.Count(nameof(ReissueAsync));
        return Task.FromResult(ValueResult<CertificateOrderState, PanelRefusalReason>.Done(DefaultOrder));
    }

    /// <inheritdoc />
    public Task<ValueResult<CertificateOrderState, PanelRefusalReason>> RenewAsync(CertificateRenewContext context, CancellationToken ct)
    {
        _calls.Count(nameof(RenewAsync));
        var renewed = DefaultOrder with { ProvisioningRef = "ord-2" };
        return Task.FromResult(_ordered.Add(context.Order.ServiceReference)
            ? ValueResult<CertificateOrderState, PanelRefusalReason>.Done(renewed)
            : ValueResult<CertificateOrderState, PanelRefusalReason>.AlreadyDone(renewed));
    }

    /// <inheritdoc />
    public Task<PanelActionResult> CancelAsync(CertificateActionContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(CancelAsync));
        if (Cancel is not null)
        {
            return Task.FromResult(Cancel(call));
        }

        if (!HoldsOrder)
        {
            return Task.FromResult(PanelActionResult.NotFound());
        }

        return Task.FromResult(call == 1 ? PanelActionResult.Done() : PanelActionResult.AlreadyDone());
    }

    /// <inheritdoc />
    public Task<PanelActionResult> RevokeAsync(CertificateActionContext context, CancellationToken ct)
    {
        var call = _calls.Count(nameof(RevokeAsync));
        if (!SupportsRevoke)
        {
            return Task.FromResult(PanelActionResult.NotSupported());
        }

        return Task.FromResult(call == 1 ? PanelActionResult.Done() : PanelActionResult.AlreadyDone());
    }

    /// <inheritdoc />
    public Task<PanelConnectionTestResult> TestServerConnectionAsync(PanelTestConnectionContext context, CancellationToken ct)
    {
        throw new NotSupportedException("Not used by the certificate contract tests.");
    }
}
