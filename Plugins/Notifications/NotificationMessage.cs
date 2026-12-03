using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Notifications;

/// <summary>
/// One message the host asks a notification channel to send, about one business event, for one audience. It carries only
/// what a short message may show: never a password, a token, card data or the body of an invoice. The host builds it with
/// <see cref="Create"/>; the printed form masks <see cref="Text"/> and <see cref="Recipient"/>, which may hold personal data.
/// </summary>
/// <param name="EventId">
/// The host's id of this message, the same on every delivery of it, so a channel keys its idempotency on it: a second
/// delivery of an id the channel already sent must not send again. It already names the audience, so two messages of one
/// event (one for staff, one for the client) have two ids. 1 to <see cref="MaxEventIdLength"/> ASCII letters, digits or
/// <c>. _ : -</c>.
/// </param>
/// <param name="Kind">What happened, a name from <see cref="NotificationEventKinds"/> or one of a later SDK.</param>
/// <param name="Audience">Who the message is for.</param>
/// <param name="Locale">The language <see cref="Text"/> is written in, a lower case BCP 47 tag such as <c>en</c> or <c>pt-br</c>.</param>
/// <param name="Text">
/// The ready to send message in <see cref="Locale"/>: plain text (no markup), one to a few lines, at most
/// <see cref="MaxTextLength"/> characters, no control character but a line feed. A channel that has its own template may
/// build its message from the other members instead, and escapes the text for its own markup when it has one.
/// </param>
/// <param name="Reference">
/// The number of the record the event is about as staff and the client see it (an order, invoice or ticket number), or
/// <see langword="null"/> when there is none. At most <see cref="MaxReferenceLength"/> characters with no control character.
/// </param>
/// <param name="AdminUrl">The absolute https address of the record in the admin panel, or <see langword="null"/>. Given only on a <see cref="NotificationAudience.Staff"/> message.</param>
/// <param name="ClientUrl">The absolute https address of the record in the client area, or <see langword="null"/>.</param>
/// <param name="Recipient">
/// The address to send a <see cref="NotificationAudience.Client"/> message to, given by the host only when the client agreed
/// to be reached there; always <see langword="null"/> on a <see cref="NotificationAudience.Staff"/> message.
/// </param>
/// <param name="OccurredAt">When the event happened (UTC).</param>
public sealed partial record NotificationMessage(
    string EventId,
    string Kind,
    NotificationAudience Audience,
    string Locale,
    [property: SecretMember] string Text,
    string? Reference,
    Uri? AdminUrl,
    Uri? ClientUrl,
    [property: SecretMember] NotificationRecipient? Recipient,
    DateTimeOffset OccurredAt)
{
    /// <summary>The longest <see cref="EventId"/>.</summary>
    public const int MaxEventIdLength = 128;

    /// <summary>The longest <see cref="Text"/>.</summary>
    public const int MaxTextLength = 1000;

    /// <summary>The longest <see cref="Reference"/>.</summary>
    public const int MaxReferenceLength = 64;

    /// <summary>The longest <see cref="Locale"/>.</summary>
    public const int MaxLocaleLength = 16;

    /// <summary>Builds a checked message.</summary>
    /// <param name="eventId">The stable id of the message.</param>
    /// <param name="kind">What happened.</param>
    /// <param name="audience">Who the message is for.</param>
    /// <param name="locale">The language of the text.</param>
    /// <param name="text">The ready to send text.</param>
    /// <param name="reference">The record number, or <see langword="null"/>.</param>
    /// <param name="adminUrl">The admin address of the record, or <see langword="null"/>.</param>
    /// <param name="clientUrl">The client area address of the record, or <see langword="null"/>.</param>
    /// <param name="recipient">The client's address for a client message, or <see langword="null"/>.</param>
    /// <param name="occurredAt">When the event happened.</param>
    /// <returns>The message, with <paramref name="occurredAt"/> in UTC.</returns>
    /// <exception cref="ArgumentNullException">A required argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">An argument breaks its rule; the message names the argument, never its value.</exception>
    public static NotificationMessage Create(
        string eventId,
        string kind,
        NotificationAudience audience,
        string locale,
        string text,
        string? reference,
        Uri? adminUrl,
        Uri? clientUrl,
        NotificationRecipient? recipient,
        DateTimeOffset occurredAt)
    {
        ArgumentNullException.ThrowIfNull(eventId);
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(locale);
        ArgumentNullException.ThrowIfNull(text);

        if (!IsValidEventId(eventId))
        {
            throw new ArgumentException(
                $"The event id is 1 to {MaxEventIdLength} ASCII letters, digits, '.', '_', ':' or '-'.", nameof(eventId));
        }

        if (!NotificationEventKinds.IsValid(kind))
        {
            throw new ArgumentException("The kind does not have the shape of a notification kind.", nameof(kind));
        }

        if (!Enum.IsDefined(audience))
        {
            throw new ArgumentException("The audience is not a defined value.", nameof(audience));
        }

        if (!IsValidLocale(locale))
        {
            throw new ArgumentException("The locale is not a lower case BCP 47 tag.", nameof(locale));
        }

        if (!IsValidText(text))
        {
            throw new ArgumentException(
                $"The text is 1 to {MaxTextLength} characters with no control character but a line feed.", nameof(text));
        }

        if (reference is not null && !IsValidReference(reference))
        {
            throw new ArgumentException(
                $"The reference is 1 to {MaxReferenceLength} characters with no control character.", nameof(reference));
        }

        if (adminUrl is not null && (audience != NotificationAudience.Staff || !IsHttpsAddress(adminUrl)))
        {
            throw new ArgumentException("The admin address is an absolute https address on a staff message.", nameof(adminUrl));
        }

        if (clientUrl is not null && !IsHttpsAddress(clientUrl))
        {
            throw new ArgumentException("The client address is an absolute https address.", nameof(clientUrl));
        }

        if (recipient is not null && audience != NotificationAudience.Client)
        {
            throw new ArgumentException("Only a client message carries a recipient.", nameof(recipient));
        }

        return new NotificationMessage(
            eventId, kind, audience, locale, text, reference, adminUrl, clientUrl, recipient, occurredAt.ToUniversalTime());
    }

    /// <summary>Tells whether a value is a valid <see cref="EventId"/>.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for 1 to <see cref="MaxEventIdLength"/> ASCII letters, digits, <c>.</c>, <c>_</c>, <c>:</c> or <c>-</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsValidEventId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length is > 0 and <= MaxEventIdLength
            && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or ':' or '-');
    }

    /// <summary>Tells whether a value is a lower case BCP 47 tag of the plain shape <c>xx</c> or <c>xx-yy</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for lower case ASCII letters and digits in parts of 1 to 8, joined by <c>-</c>, the first part letters only.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsValidLocale(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length is 0 or > MaxLocaleLength)
        {
            return false;
        }

        var parts = value.Split('-');
        return parts[0].Length is >= 2 and <= 8
            && parts[0].All(char.IsAsciiLetterLower)
            && parts.Skip(1).All(p => p.Length is >= 1 and <= 8 && p.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c)));
    }

    /// <summary>Tells whether a value is a valid <see cref="Text"/>.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for 1 to <see cref="MaxTextLength"/> characters, not only white space, with no control character but a line feed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsValidText(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length is > 0 and <= MaxTextLength
            && !string.IsNullOrWhiteSpace(value)
            && !value.Any(c => char.IsControl(c) && c != '\n');
    }

    /// <summary>Tells whether a value is a valid <see cref="Reference"/>.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for 1 to <see cref="MaxReferenceLength"/> characters, not only white space, with no control character.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsValidReference(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length is > 0 and <= MaxReferenceLength
            && !string.IsNullOrWhiteSpace(value)
            && !value.Any(char.IsControl);
    }

    /// <summary>Tells whether an address is absolute, https and carries no user information.</summary>
    /// <param name="address">The address.</param>
    /// <returns><see langword="true"/> for an absolute https address without user information.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="address"/> is <see langword="null"/>.</exception>
    public static bool IsHttpsAddress(Uri address)
    {
        ArgumentNullException.ThrowIfNull(address);
        return address.IsAbsoluteUri
            && address.Scheme == Uri.UriSchemeHttps
            && string.IsNullOrEmpty(address.UserInfo);
    }
}
