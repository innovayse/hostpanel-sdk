using Hostpanel.Sdk.Plugins.Registrar;
using Hostpanel.Sdk.Tests.Fakes;

namespace Hostpanel.Sdk.Tests.Registrar;

/// <summary>Tests of <see cref="RegistrarPhone"/> and the structured phone members of <see cref="RegistrarContact"/>.</summary>
public sealed class RegistrarPhoneTests
{
    /// <summary>Valid parts make a number whose E.164 and EPP forms join the parts.</summary>
    [Theory]
    [InlineData(1, "5550100", "+15550100", "+1.5550100")]
    [InlineData(374, "10123456", "+37410123456", "+374.10123456")]
    [InlineData(44, "2071838750", "+442071838750", "+44.2071838750")]
    public void Create_ValidParts_FormatsE164AndEpp(int code, string national, string e164, string epp)
    {
        var phone = RegistrarPhone.Create(code, national);

        phone.CountryCallingCode.Should().Be(code);
        phone.NationalNumber.Should().Be(national);
        phone.E164.Should().Be(e164);
        phone.ToEpp().Should().Be(epp);
    }

    /// <summary>Parts that are not an E.164 number are refused.</summary>
    [Theory]
    [InlineData(0, "5550100")]
    [InlineData(1000, "5550100")]
    [InlineData(1, "")]
    [InlineData(1, null)]
    [InlineData(1, "555-0100")]
    [InlineData(1, "+5550100")]
    [InlineData(1, "５５５")]
    [InlineData(374, "1234567890123")]
    public void TryCreate_InvalidParts_IsRefused(int code, string? national)
    {
        RegistrarPhone.TryCreate(code, national, out var phone).Should().BeFalse();
        phone.Should().BeNull();
        FluentActions.Invoking(() => RegistrarPhone.Create(code, national!)).Should().Throw<ArgumentException>();
    }

    /// <summary>A number at the 15 digit limit is accepted.</summary>
    [Fact]
    public void TryCreate_FifteenDigits_IsAccepted()
    {
        RegistrarPhone.TryCreate(374, "123456789012", out var phone).Should().BeTrue();
        phone!.E164.Should().HaveLength(16);
    }

    /// <summary>The number is personal data, so only the country calling code prints in clear.</summary>
    [Fact]
    public void ToString_MasksTheNumber()
    {
        var printed = RegistrarPhone.Create(374, "10123456").ToString();

        printed.Should().NotContain("10123456").And.Contain("CountryCallingCode = 374").And.Contain("NationalNumber = ***").And.Contain("E164 = ***");
    }

    /// <summary>A contact built the old way has no structured numbers, and one built with them carries and masks them.</summary>
    [Fact]
    public void Contact_StructuredNumbers_AreOptionalAndMasked()
    {
        RegistrarFixtures.Contact.PhoneNumber.Should().BeNull();
        RegistrarFixtures.Contact.FaxNumber.Should().BeNull();

        var contact = RegistrarFixtures.Contact with { PhoneNumber = RegistrarPhone.Create(1, "5550100"), FaxNumber = RegistrarPhone.Create(1, "5550199") };

        contact.PhoneNumber!.ToEpp().Should().Be("+1.5550100");
        contact.FaxNumber!.ToEpp().Should().Be("+1.5550199");
        contact.ToString().Should().NotContain("5550100").And.NotContain("5550199");
        typeof(RegistrarContact).GetConstructors().Select(constructor => constructor.GetParameters().Length).Should().Contain(11);
    }

    /// <summary>Two numbers with the same parts are equal.</summary>
    [Fact]
    public void Equality_IsByValue()
    {
        RegistrarPhone.Create(374, "10123456").Should().Be(RegistrarPhone.Create(374, "10123456"));
    }
}
