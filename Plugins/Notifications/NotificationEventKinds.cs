namespace Hostpanel.Sdk.Plugins.Notifications;

/// <summary>
/// The catalogue of <see cref="NotificationMessage.Kind"/> values: what happened, as a stable lower case dotted name. It is
/// a string catalogue rather than an enum so a host may send a kind added in a later SDK to a plugin built on this one; a
/// plugin renders a kind it does not know from <see cref="NotificationMessage.Text"/>, which is always there, and never
/// refuses it. A name, once published, keeps its meaning.
/// </summary>
public static class NotificationEventKinds
{
    /// <summary>The longest kind.</summary>
    public const int MaxLength = 64;

    /// <summary>A client placed an order.</summary>
    public const string OrderCreated = "order.created";

    /// <summary>An invoice was paid in full.</summary>
    public const string InvoicePaid = "invoice.paid";

    /// <summary>An invoice passed its due date unpaid.</summary>
    public const string InvoiceOverdue = "invoice.overdue";

    /// <summary>A client opened a support ticket.</summary>
    public const string TicketOpened = "ticket.opened";

    /// <summary>A client replied to a support ticket.</summary>
    public const string TicketClientReplied = "ticket.client_replied";

    /// <summary>Staff replied to a support ticket.</summary>
    public const string TicketStaffReplied = "ticket.staff_replied";

    /// <summary>A client's service was suspended.</summary>
    public const string ServiceSuspended = "service.suspended";

    /// <summary>Creating or changing a client's service on its server failed and needs staff.</summary>
    public const string ServiceProvisioningFailed = "service.provisioning_failed";

    /// <summary>Registering a domain at its registrar failed and needs staff.</summary>
    public const string DomainRegistrationFailed = "domain.registration_failed";

    /// <summary>A visitor sent the public website's contact form.</summary>
    public const string ContactMessage = "contact.message";

    /// <summary>Staff asked for a test message from the admin panel; it carries no business record.</summary>
    public const string ChannelTest = "channel.test";

    /// <summary>Gets every kind this SDK defines, in the order above.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        OrderCreated,
        InvoicePaid,
        InvoiceOverdue,
        TicketOpened,
        TicketClientReplied,
        TicketStaffReplied,
        ServiceSuspended,
        ServiceProvisioningFailed,
        DomainRegistrationFailed,
        ContactMessage,
        ChannelTest,
    ];

    /// <summary>
    /// Tells whether a value has the shape of a kind: two or more dot separated parts, each a lower case ASCII letter
    /// followed by lower case ASCII letters, digits or <c>_</c>, at most <see cref="MaxLength"/> in all. It does not ask
    /// whether this SDK defines the kind.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for the shape of a kind.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static bool IsValid(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length is 0 or > MaxLength)
        {
            return false;
        }

        var parts = value.Split('.');
        return parts.Length >= 2 && parts.All(IsPart);
    }

    /// <summary>Tells whether one dot separated part of a kind is well formed.</summary>
    /// <param name="part">The part.</param>
    /// <returns><see langword="true"/> for a lower case letter followed by lower case letters, digits or <c>_</c>.</returns>
    private static bool IsPart(string part)
    {
        return part.Length > 0
            && char.IsAsciiLetterLower(part[0])
            && part.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_');
    }
}
