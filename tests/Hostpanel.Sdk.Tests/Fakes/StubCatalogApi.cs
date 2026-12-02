using Hostpanel.Sdk.Plugins.Host;

namespace Hostpanel.Sdk.Tests.Fakes;

/// <summary>A host API with the catalogue capability that answers from a fixed list and is never otherwise called.</summary>
internal sealed class StubCatalogApi : IPluginHostCatalogApi
{
    /// <summary>The products the stub knows.</summary>
    private readonly IReadOnlyList<PluginProduct> _products;

    /// <summary>Initializes the stub.</summary>
    /// <param name="products">The products the stub knows.</param>
    public StubCatalogApi(params PluginProduct[] products)
    {
        _products = products;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PluginProduct>> GetProductsAsync(IReadOnlyCollection<int> productIds, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        var wanted = productIds.ToHashSet();
        if (wanted.Count > IPluginHostCatalogApi.MaxProductIds)
        {
            throw new ArgumentException("Too many product ids.", nameof(productIds));
        }

        IReadOnlyList<PluginProduct> found = _products.Where(p => wanted.Contains(p.Id)).OrderBy(p => p.Id).ToList();
        return Task.FromResult(found);
    }

    /// <inheritdoc />
    public Task<PluginClientProfile?> GetProfileAsync(CancellationToken ct)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PluginClientService>> ListServicesAsync(CancellationToken ct)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PluginClientInvoice>> ListInvoicesAsync(CancellationToken ct)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public Task<PluginSshAccess> IssueSshAccessAsync(int serviceId, string label, CancellationToken ct)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public Task RevokeSshAccessAsync(int serviceId, Guid keyId, CancellationToken ct)
    {
        throw new NotSupportedException();
    }
}
