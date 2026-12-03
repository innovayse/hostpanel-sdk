using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Fraud;

/// <summary>
/// What a scoring service made of a request. Build it with <see cref="Create"/>, which refuses a score outside 0 to 100, an
/// undefined reason and a malformed country, so the host can trust the shape of every answer built that way. The host
/// checks an answer built through the constructor again and drops it when it breaks these rules.
/// </summary>
/// <param name="Score">The risk, 0 (none) to 100 (certain fraud), on the scale of the service mapped to this range.</param>
/// <param name="Reasons">The reasons the service gave, each at most once.</param>
/// <param name="IpCountry">The country of the IP address (ISO 3166-1 alpha-2, upper case), or <see langword="null"/>.</param>
public sealed record FraudScore(int Score, IReadOnlyList<FraudScoreReason> Reasons, string? IpCountry)
{
    /// <summary>The lowest score.</summary>
    public const int MinScore = 0;

    /// <summary>The highest score.</summary>
    public const int MaxScore = 100;

    /// <summary>Builds a checked answer.</summary>
    /// <param name="score">The risk, <see cref="MinScore"/> to <see cref="MaxScore"/>.</param>
    /// <param name="reasons">The reasons; a repeat is kept once.</param>
    /// <param name="ipCountry">The IP country, two ASCII letters in any case, or <see langword="null"/>.</param>
    /// <returns>The answer, with the reasons in their first order and the country upper case.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="score"/> is outside the range.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="reasons"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A reason is not defined, or <paramref name="ipCountry"/> is not two ASCII letters.</exception>
    public static FraudScore Create(int score, IEnumerable<FraudScoreReason> reasons, string? ipCountry)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(score, MinScore);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(score, MaxScore);
        ArgumentNullException.ThrowIfNull(reasons);

        var distinct = reasons.Distinct().ToList();
        if (distinct.Any(reason => !Enum.IsDefined(reason)))
        {
            throw new ArgumentException("A reason is not a defined value.", nameof(reasons));
        }

        if (ipCountry is not null && !IsCountry(ipCountry))
        {
            throw new ArgumentException("The IP country is not an ISO 3166-1 alpha-2 code.", nameof(ipCountry));
        }

        return new FraudScore(score, distinct, ipCountry?.ToUpperInvariant());
    }

    /// <summary>Tells whether a value has the shape of an ISO 3166-1 alpha-2 code: two ASCII letters.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for two ASCII letters.</returns>
    public static bool IsCountry(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length == 2 && value.All(char.IsAsciiLetter);
    }
}
