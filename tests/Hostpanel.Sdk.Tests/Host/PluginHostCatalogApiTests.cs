using Hostpanel.Sdk.Plugins.Host;
using Hostpanel.Sdk.Tests.Fakes;

namespace Hostpanel.Sdk.Tests.Host;

/// <summary>Pins the shape of <see cref="IPluginHostCatalogApi"/> and <see cref="PluginProduct"/>.</summary>
public sealed class PluginHostCatalogApiTests
{
    /// <summary>The capability extends the host API and declares exactly one abstract operation.</summary>
    [Fact]
    public void CatalogApi_ExtendsHostApi_WithOneAbstractOperation()
    {
        var api = typeof(IPluginHostCatalogApi);

        api.GetInterfaces().Should().Contain(typeof(IPluginHostApi));
        api.GetMethods().Select(method => method.Name).Should().Equal("GetProductsAsync");
        api.GetMethods().Should().OnlyContain(method => method.IsAbstract);
    }

    /// <summary>The host API itself gains no member, so hosts and plugins built on an earlier version still load.</summary>
    [Fact]
    public void HostApi_HasNoProductOperation()
    {
        typeof(IPluginHostApi).GetMethods().Should().NotContain(method => method.Name == "GetProductsAsync");
    }

    /// <summary>The cap on one call is part of the contract.</summary>
    [Fact]
    public void MaxProductIds_IsFifty()
    {
        IPluginHostCatalogApi.MaxProductIds.Should().Be(50);
    }

    /// <summary>A plugin detects the capability with a type test, and the answer leaves unknown ids out.</summary>
    [Fact]
    public async Task CatalogApi_TypeTest_AndRead_AnswerTheKnownProducts()
    {
        IPluginHostApi host = new StubCatalogApi(new PluginProduct(36, "AI Site"), new PluginProduct(12, "Credits"));
        IPluginHostApi plain = new StubHostApi();

        (plain is IPluginHostCatalogApi).Should().BeFalse();
        (host is IPluginHostCatalogApi).Should().BeTrue();

        var products = await ((IPluginHostCatalogApi)host).GetProductsAsync([36, 12, 99, 36], CancellationToken.None);

        products.Should().Equal(new PluginProduct(12, "Credits"), new PluginProduct(36, "AI Site"));
    }

    /// <summary>The record compares by value, so a plugin can match it in its own tests.</summary>
    [Fact]
    public void PluginProduct_ComparesByValue()
    {
        new PluginProduct(1, "A").Should().Be(new PluginProduct(1, "A"));
        new PluginProduct(1, "A").Should().NotBe(new PluginProduct(1, "B"));
    }
}
