using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Tests.Provisioning;

/// <summary>Tests of the shape of the optional account rules and reseller capabilities of a panel plugin.</summary>
public sealed class PanelOptionalCapabilitiesTests
{
    /// <summary>The manifest names are stable.</summary>
    [Fact]
    public void Capability_Names_AreStable()
    {
        PluginCapabilities.ProvisioningPanelAccountRules.Should().Be("provisioningPanelAccountRules");
        PluginCapabilities.ProvisioningPanelReseller.Should().Be("provisioningPanelReseller");
    }

    /// <summary>The account rules extend the panel contract with one method and leave the base contract unchanged.</summary>
    [Fact]
    public void AccountRules_ExtendsThePanelContract()
    {
        typeof(IProvisioningPanelAccountRulesPlugin).GetInterfaces().Should().Contain(typeof(IProvisioningPanelPlugin));
        typeof(IProvisioningPanelAccountRulesPlugin).GetMethods().Select(method => method.Name)
            .Should().Equal(nameof(IProvisioningPanelAccountRulesPlugin.CheckAccountNamesAsync));
        typeof(IProvisioningPanelPlugin).GetMethod(nameof(IProvisioningPanelAccountRulesPlugin.CheckAccountNamesAsync)).Should().BeNull();
    }

    /// <summary>The reseller capability extends the panel contract with a create and a list and leaves the base contract unchanged.</summary>
    [Fact]
    public void Reseller_ExtendsThePanelContract()
    {
        typeof(IProvisioningPanelResellerPlugin).GetInterfaces().Should().Contain(typeof(IProvisioningPanelPlugin));
        typeof(IProvisioningPanelResellerPlugin).GetMethods().Select(method => method.Name).Should().BeEquivalentTo(
            nameof(IProvisioningPanelResellerPlugin.CreateResellerAsync), nameof(IProvisioningPanelResellerPlugin.ListResellersAsync));
        typeof(IProvisioningPanelPlugin).GetMethod(nameof(IProvisioningPanelResellerPlugin.CreateResellerAsync)).Should().BeNull();
    }
    /// <summary>The reinstall capability extends the panel contract with one method and has a stable manifest name.</summary>
    [Fact]
    public void Reinstall_ExtendsThePanelContract()
    {
        PluginCapabilities.ProvisioningPanelReinstall.Should().Be("provisioningPanelReinstall");
        typeof(IProvisioningPanelReinstallPlugin).GetInterfaces().Should().Contain(typeof(IProvisioningPanelPlugin));
        typeof(IProvisioningPanelReinstallPlugin).GetMethods().Select(method => method.Name)
            .Should().Equal(nameof(IProvisioningPanelReinstallPlugin.ReinstallAccountAsync));
        typeof(IProvisioningPanelPlugin).GetMethod(nameof(IProvisioningPanelReinstallPlugin.ReinstallAccountAsync)).Should().BeNull();
    }

    /// <summary>The create context has optional product options, null unless the host sets them, like the package change context.</summary>
    [Fact]
    public void CreateContext_ProductOptions_AreOptional()
    {
        var property = typeof(PanelCreateAccountContext).GetProperty(nameof(PanelCreateAccountContext.ProductOptions));

        property.Should().NotBeNull();
        property!.PropertyType.Should().Be(typeof(PanelChangePackageContext).GetProperty(nameof(PanelChangePackageContext.ProductOptions))!.PropertyType);
        property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers().Should().Contain(typeof(System.Runtime.CompilerServices.IsExternalInit));
    }
}
