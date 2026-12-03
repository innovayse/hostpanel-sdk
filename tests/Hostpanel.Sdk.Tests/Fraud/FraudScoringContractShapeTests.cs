using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Fraud;
using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Tests.Fraud;

/// <summary>Tests of the shapes of the fraud scoring contract: the factory, masking, enum values and the capability.</summary>
public sealed class FraudScoringContractShapeTests
{
    /// <summary>A valid answer keeps its score, keeps each reason once in order and upper-cases the country.</summary>
    [Fact]
    public void Create_Valid_NormalisesReasonsAndCountry()
    {
        var score = FraudScore.Create(
            42, [FraudScoreReason.AnonymousIp, FraudScoreReason.HighRisk, FraudScoreReason.AnonymousIp], "de");

        score.Score.Should().Be(42);
        score.Reasons.Should().Equal(FraudScoreReason.AnonymousIp, FraudScoreReason.HighRisk);
        score.IpCountry.Should().Be("DE");
    }

    /// <summary>The ends of the range are valid scores.</summary>
    /// <param name="value">A score at an end of the range.</param>
    [Theory]
    [InlineData(FraudScore.MinScore)]
    [InlineData(FraudScore.MaxScore)]
    public void Create_RangeEnds_AreAccepted(int value)
    {
        FraudScore.Create(value, [], null).Score.Should().Be(value);
    }

    /// <summary>A score outside 0 to 100 is refused.</summary>
    /// <param name="value">A score outside the range.</param>
    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Create_OutOfRange_Throws(int value)
    {
        var build = () => FraudScore.Create(value, [], null);

        build.Should().Throw<ArgumentOutOfRangeException>();
    }

    /// <summary>A reason that is not defined is refused.</summary>
    [Fact]
    public void Create_UndefinedReason_Throws()
    {
        var build = () => FraudScore.Create(10, [(FraudScoreReason)0], null);

        build.Should().Throw<ArgumentException>();
    }

    /// <summary>A country that is not two ASCII letters is refused.</summary>
    /// <param name="country">A malformed country.</param>
    [Theory]
    [InlineData("")]
    [InlineData("D")]
    [InlineData("DEU")]
    [InlineData("D1")]
    [InlineData("ÄÖ")]
    public void Create_MalformedCountry_Throws(string country)
    {
        var build = () => FraudScore.Create(10, [], country);

        build.Should().Throw<ArgumentException>();
    }

    /// <summary>A null reason list is refused.</summary>
    [Fact]
    public void Create_NullReasons_Throws()
    {
        var build = () => FraudScore.Create(10, null!, null);

        build.Should().Throw<ArgumentNullException>();
    }

    /// <summary>The printed context never shows the IP address, the e-mail address or the order reference.</summary>
    [Fact]
    public void Context_ToString_MasksPersonalData()
    {
        var context = new FraudScoringContext(
            FraudScoringEvent.Order,
            "203.0.113.7",
            "someone@example.com",
            "example.com",
            "DE",
            new FraudScoringAddress("Main Street 1", null, "Berlin", null, "10115", "DE"),
            "ORD-12345",
            12.50m,
            "EUR");

        var text = context.ToString();

        text.Should().NotContain("203.0.113.7")
            .And.NotContain("someone@")
            .And.NotContain("ORD-12345")
            .And.NotContain("Main Street")
            .And.NotContain("Berlin")
            .And.NotContain("10115");
    }

    /// <summary>The enums are pinned: values are appended, never renumbered, and zero is not a value.</summary>
    [Fact]
    public void Enums_Values_ArePinned()
    {
        Enum.GetValues<FraudScoringEvent>().Select(value => (int)value).Should().Equal(1, 2);
        Enum.IsDefined((FraudScoringEvent)0).Should().BeFalse();
        Enum.GetValues<FraudScoreReason>().Select(value => value.ToString()).Should().Equal("HighRisk", "AnonymousIp");
        Enum.GetValues<FraudScoreReason>().Select(value => (int)value).Should().Equal(1, 2);
        Enum.IsDefined((FraudScoreReason)0).Should().BeFalse();
    }

    /// <summary>The capability has its manifest name.</summary>
    [Fact]
    public void Capability_IsNamed()
    {
        PluginCapabilities.FraudScoring.Should().Be("fraudScoring");
    }
}
