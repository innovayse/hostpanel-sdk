using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Notifications;

/// <summary>
/// An address the host gives a channel for a <see cref="NotificationAudience.Client"/> message: only one the client agreed
/// to be reached at for notifications. The printed form masks the address. Build it with <see cref="Create"/>, which checks
/// the shape of the address for its kind.
/// </summary>
/// <param name="Kind">What kind of address it is.</param>
/// <param name="Address">
/// The address: an E.164 number for <see cref="NotificationRecipientKind.Phone"/>, an e-mail address for
/// <see cref="NotificationRecipientKind.Email"/>. A channel never writes it to a log line, an exception or a result.
/// </param>
public sealed partial record NotificationRecipient(
    NotificationRecipientKind Kind,
    [property: SecretMember] string Address)
{
    /// <summary>The longest e-mail address (the RFC 5321 path limit).</summary>
    public const int MaxEmailLength = 254;

    /// <summary>Builds a checked recipient.</summary>
    /// <param name="kind">What kind of address it is.</param>
    /// <param name="address">The address.</param>
    /// <returns>The recipient.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="address"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The kind is not defined, or the address does not have the shape of its kind.</exception>
    public static NotificationRecipient Create(NotificationRecipientKind kind, string address)
    {
        ArgumentNullException.ThrowIfNull(address);

        var valid = kind switch
        {
            NotificationRecipientKind.Phone => IsE164(address),
            NotificationRecipientKind.Email => IsEmail(address),
            _ => throw new ArgumentException("The recipient kind is not a defined value.", nameof(kind)),
        };
        if (!valid)
        {
            // The address itself is never put in the message.
            throw new ArgumentException($"The address is not a valid {kind} address.", nameof(address));
        }

        return new NotificationRecipient(kind, address);
    }

    /// <summary>Tells whether a value is an E.164 number: a <c>+</c>, a first digit 1 to 9 and 1 to 14 more digits.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for an E.164 number.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsE164(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length is >= 3 and <= 16
            && value[0] == '+'
            && value[1] is >= '1' and <= '9'
            && value.AsSpan(2).IndexOfAnyExceptInRange('0', '9') < 0;
    }

    /// <summary>
    /// Tells whether a value has the plain shape of an e-mail address: one <c>@</c> with text on both sides, no white space
    /// or control character, at most <see cref="MaxEmailLength"/> characters.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for that shape.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsEmail(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var at = value.IndexOf('@', StringComparison.Ordinal);
        return value.Length <= MaxEmailLength
            && at > 0
            && at == value.LastIndexOf('@')
            && at < value.Length - 1
            && !value.Any(c => char.IsWhiteSpace(c) || char.IsControl(c));
    }
}
