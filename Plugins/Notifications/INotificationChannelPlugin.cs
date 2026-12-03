using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Notifications;

/// <summary>
/// Optional contract for a plugin that lists the <see cref="Manifest.PluginCapabilities.NotificationChannel"/> capability:
/// it sends short messages about business events (a new order, a paid invoice, a new ticket, a failed provisioning, a
/// contact form message) to a channel such as text messages, a team chat or a messenger. Any plugin type may carry it;
/// a channel is usually an <see cref="Enums.PluginType.App"/> plugin.
/// </summary>
/// <remarks>
/// <para>
/// The host decides what is sent where: staff choose, per channel, which <see cref="NotificationEventKinds"/> it gets, and
/// the host records each message in its own outbox in the same transaction as the event, then delivers it from a
/// background queue. A failed or slow channel therefore never blocks or fails the business operation that raised the
/// event.
/// </para>
/// <para>
/// Delivery is at least once. The host delivers a message again, with the same <see cref="NotificationMessage.EventId"/>,
/// after a <see cref="NotificationDeliveryOutcome.RetryLater"/>, an exception, or a call that outlived the host's time
/// limit, until its attempts are used up; then it records the message as failed. A channel whose service has an
/// idempotency key passes the event id as that key; any other keeps a marker per event id (for example in the plugin
/// store) so a repeated delivery does not post a duplicate, and answers <see cref="NotificationDeliveryOutcome.Delivered"/>
/// for an id it already sent.
/// </para>
/// <para>
/// The rules a plugin keeps:
/// </para>
/// <list type="bullet">
/// <item><description>Answer with a <see cref="NotificationDeliveryResult"/> for every outcome of the service. An exception
/// is treated as <see cref="NotificationDeliveryOutcome.RetryLater"/> but logged as a broken plugin.</description></item>
/// <item><description>Answer <see cref="NotificationDeliveryOutcome.Failed"/>, not a retry, when the service may already
/// have accepted the message (a timeout after the request was sent), so a retry can never deliver it twice.</description></item>
/// <item><description>Do not wait out a long rate limit inside the call: answer <see cref="NotificationDeliveryOutcome.RetryLater"/>
/// with the wait the service asked for. The host cancels the token after its own time limit.</description></item>
/// <item><description>A kind the plugin does not know is still sent, from <see cref="NotificationMessage.Text"/>. An audience
/// or recipient kind the channel cannot serve is <see cref="NotificationDeliveryOutcome.Skipped"/>.</description></item>
/// <item><description>Credentials, the recipient address, the text and the service's own answer are never put in a log
/// line, an exception message or the result; <see cref="NotificationDeliveryResult.Reason"/> is a short code.</description></item>
/// </list>
/// </remarks>
public interface INotificationChannelPlugin
{
    /// <summary>Sends one message.</summary>
    /// <param name="message">What to send.</param>
    /// <param name="ct">Cancellation token; cancelled when the host stops waiting or shuts down.</param>
    /// <returns>What became of the message.</returns>
    Task<NotificationDeliveryResult> DeliverAsync(NotificationMessage message, CancellationToken ct);
}
