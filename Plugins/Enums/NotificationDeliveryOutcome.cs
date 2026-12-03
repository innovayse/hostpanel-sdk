namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>What became of one <see cref="Notifications.NotificationMessage"/>. Values start at 1; 0 is not an outcome.</summary>
public enum NotificationDeliveryOutcome
{
    /// <summary>The channel accepted the message, now or in an earlier delivery of the same event id. The host is done.</summary>
    Delivered = 1,

    /// <summary>
    /// The message was not sent and may be sent later: the service was rate limited, busy or unreachable before it
    /// accepted anything. The host delivers the same message (same event id) again after
    /// <see cref="Notifications.NotificationDeliveryResult.RetryAfter"/>, or after its own back off when that is <see langword="null"/>,
    /// until its attempts are used up.
    /// </summary>
    RetryLater = 2,

    /// <summary>
    /// The message will never be sent: the service refused it for good (a wrong credential, an invalid recipient), or the
    /// outcome of an earlier send is unknown and sending again could deliver it twice. The host records the failure and
    /// does not retry.
    /// </summary>
    Failed = 3,

    /// <summary>
    /// The channel deliberately sent nothing: it does not serve this audience or kind, or it has no recipient for it. The
    /// host records the message as settled, not as a failure.
    /// </summary>
    Skipped = 4,
}
