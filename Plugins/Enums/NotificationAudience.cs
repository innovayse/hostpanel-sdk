namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>Who a <see cref="Notifications.NotificationMessage"/> is for. Values start at 1; 0 is not an audience.</summary>
public enum NotificationAudience
{
    /// <summary>
    /// The operator's staff. The channel sends it to the place its own settings name (a staff phone number, a chat, a
    /// channel); the message carries no recipient.
    /// </summary>
    Staff = 1,

    /// <summary>
    /// The client the event is about. The host sends one only with a <see cref="Notifications.NotificationMessage.Recipient"/> the client
    /// agreed to be reached at for notifications; a channel that cannot reach a client answers
    /// <see cref="NotificationDeliveryOutcome.Skipped"/>.
    /// </summary>
    Client = 2,
}
