using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Hostpanel.Sdk.Plugins.Diagnostics;

namespace Hostpanel.Sdk.Plugins.Registrar;

/// <summary>
/// A phone or fax number the host has parsed and validated, split into its ITU-T E.164 parts: the country calling code
/// and the national significant number. A registrar plugin formats it from these parts and never parses free text, so
/// every registrar gets the same number. An instance is always valid: it is made only by <see cref="Create"/> or
/// <see cref="TryCreate"/>, and it has no member a <c>with</c> expression can change. It is personal data, so the
/// generated <c>ToString</c> prints the number masked and only the country calling code in clear.
/// </summary>
public sealed partial record RegistrarPhone
{
    /// <summary>The most digits an E.164 number has, the country calling code included.</summary>
    public const int MaxDigits = 15;

    /// <summary>The highest country calling code, which has three digits.</summary>
    public const int MaxCountryCallingCode = 999;

    /// <summary>Initializes a new instance of the <see cref="RegistrarPhone"/> class from parts that are already valid.</summary>
    /// <param name="countryCallingCode">The country calling code.</param>
    /// <param name="nationalNumber">The national significant number.</param>
    private RegistrarPhone(int countryCallingCode, string nationalNumber)
    {
        CountryCallingCode = countryCallingCode;
        NationalNumber = nationalNumber;
        E164 = string.Create(CultureInfo.InvariantCulture, $"+{countryCallingCode}{nationalNumber}");
    }

    /// <summary>Gets the country calling code, for example <c>1</c> or <c>374</c>, without a plus sign.</summary>
    public int CountryCallingCode { get; }

    /// <summary>Gets the national significant number: ASCII digits only, without a trunk prefix such as a leading <c>0</c>.</summary>
    [SecretMember]
    public string NationalNumber { get; }

    /// <summary>Gets the number in E.164 form, a plus sign and the digits, for example <c>+37410123456</c>.</summary>
    [SecretMember]
    public string E164 { get; }

    /// <summary>Creates a number from its parts.</summary>
    /// <param name="countryCallingCode">The country calling code, 1 to 999.</param>
    /// <param name="nationalNumber">The national significant number, ASCII digits only.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentException">A part is out of range or the whole is longer than <see cref="MaxDigits"/> digits.</exception>
    public static RegistrarPhone Create(int countryCallingCode, string nationalNumber)
    {
        return TryCreate(countryCallingCode, nationalNumber, out var phone)
            ? phone
            : throw new ArgumentException("The country calling code must be 1 to 999 and the national number ASCII digits, at most 15 digits in all.", nameof(nationalNumber));
    }

    /// <summary>Creates a number from its parts, or answers <see langword="false"/> when they are not a valid E.164 number.</summary>
    /// <param name="countryCallingCode">The country calling code, 1 to 999.</param>
    /// <param name="nationalNumber">The national significant number, ASCII digits only.</param>
    /// <param name="phone">The number, or <see langword="null"/> when the parts are not valid.</param>
    /// <returns><see langword="true"/> when the parts are valid.</returns>
    public static bool TryCreate(int countryCallingCode, string? nationalNumber, [NotNullWhen(true)] out RegistrarPhone? phone)
    {
        phone = null;
        if (countryCallingCode is < 1 or > MaxCountryCallingCode || string.IsNullOrEmpty(nationalNumber) || !nationalNumber.All(char.IsAsciiDigit))
        {
            return false;
        }

        var codeDigits = countryCallingCode.ToString(CultureInfo.InvariantCulture).Length;
        if (codeDigits + nationalNumber.Length > MaxDigits)
        {
            return false;
        }

        phone = new RegistrarPhone(countryCallingCode, nationalNumber);
        return true;
    }

    /// <summary>Formats the number the way EPP (RFC 5733) and most registrar APIs want it: <c>+CC.NNNN</c>, for example <c>+374.10123456</c>.</summary>
    /// <returns>The number in EPP form.</returns>
    public string ToEpp()
    {
        return string.Create(CultureInfo.InvariantCulture, $"+{CountryCallingCode}.{NationalNumber}");
    }
}
