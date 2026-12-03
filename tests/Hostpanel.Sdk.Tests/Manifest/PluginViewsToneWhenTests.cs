using Hostpanel.Sdk.Plugins.Ui;

namespace Hostpanel.Sdk.Tests.Manifest;

/// <summary>Tests of <see cref="PluginViews.ToneWhenProperty"/>, its rule members and <see cref="PluginViews.BlockTones"/>.</summary>
public sealed class PluginViewsToneWhenTests
{
    /// <summary>The JSON members are camelCase and a rule reuses the condition's <c>field</c> and <c>equals</c>.</summary>
    [Fact]
    public void ToneWhenMembers_AreCamelCaseNames()
    {
        PluginViews.ToneWhenProperty.Should().Be("toneWhen");
        PluginViews.ToneRuleFieldProperty.Should().Be("field");
        PluginViews.ToneRuleEqualsProperty.Should().Be("equals");
        PluginViews.ToneRuleToneProperty.Should().Be("tone");
    }

    /// <summary>None of the new members is a label or a route member, so the host neither translates nor resolves them.</summary>
    [Fact]
    public void ToneWhenMembers_AreNeitherLabelNorRoute()
    {
        string[] members =
        [
            PluginViews.ToneWhenProperty,
            PluginViews.ToneRuleFieldProperty,
            PluginViews.ToneRuleEqualsProperty,
            PluginViews.ToneRuleToneProperty,
        ];

        PluginViews.LabelProperties.Should().NotContain(members);
        PluginViews.RouteProperties.Should().NotContain(members);
    }

    /// <summary>The rule list has the same cap as a condition's values.</summary>
    [Fact]
    public void MaxToneRules_IsTwenty()
    {
        PluginViews.MaxToneRules.Should().Be(20);
    }

    /// <summary>The block tones are the six the panels draw, each once.</summary>
    [Fact]
    public void BlockTones_AreTheSixPanelTones()
    {
        PluginViews.BlockTones.Should().Equal("neutral", "info", "success", "warning", "danger", "primary");
        PluginViews.BlockTones.Should().OnlyHaveUniqueItems();
    }
}
