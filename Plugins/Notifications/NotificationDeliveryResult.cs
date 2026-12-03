using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Notifications;

/// <summary>
/// The answer of <see cref="INotificationChannelPlugin.DeliverAsync"/>. Build it with the factories, which keep
/// <see cref="RetryAfter"/> only on <see cref="NotificationDeliveryOutcome.RetryLater"/>, cut it to
/// <see cref="MaxRetryAfter"/> and check <see cref="Reason"/>. The host checks an answer built through the constructor
/// again (<see cref="IsWellFormed"/>) and treats one that breaks these rules as a retry with its own back off.
/// </summary>
/// <param name="Outcome">What became of the message.</param>
/// <param name="RetryAfter">
/// How long to wait before the next delivery of a <see cref="NotificationDeliveryOutcome.RetryLater"/>, or
/// <see langword="null"/> for the host's own back off.
/// </param>
/// <param name="Reason">
/// A short machine code of why the message was not delivered (for example <c>rate_limited</c>, <c>invalid_recipient</c>),
/// shown to staff and logged: lower case ASCII letters, digits and <c>_ . -</c>, at most <see cref="MaxReasonLength"/>.
/// Never the service's own text, a credential or a recipient address.
/// </param>
public sealed record NotificationDeliveryResult(
    NotificationDeliveryOutcome Outcome, TimeSpan? RetryAfter = null, string? Reason = null)
{
    /// <summary>The longest <see cref="Reason"/>.</summary>
    public const int MaxReasonLength = 64;

    /// <summary>The longest wait a plugin may ask for; the factories cut a longer one to it.</summary>
    public static readonly TimeSpan MaxRetryAfter = TimeSpan.FromHours(6);

    /// <summary>The channel accepted the message.</summary>
    /// <returns>A <see cref="NotificationDeliveryOutcome.Delivered"/> result.</returns>
    public static NotificationDeliveryResult Delivered()
    {
        return new NotificationDeliveryResult(NotificationDeliveryOutcome.Delivered);
    }

    /// <summary>The message was not sent and may be sent later.</summary>
    /// <param name="retryAfter">The wait the service asked for, or <see langword="null"/> for the host's back off; cut to <see cref="MaxRetryAfter"/>.</param>
    /// <param name="reason">A short machine code, or <see langword="null"/>.</param>
    /// <returns>A <see cref="NotificationDeliveryOutcome.RetryLater"/> result.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="retryAfter"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="reason"/> is not a valid code.</exception>
    public static NotificationDeliveryResult RetryLater(TimeSpan? retryAfter = null, string? reason = null)
    {
        if (retryAfter is { } wait)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(wait, TimeSpan.Zero, nameof(retryAfter));
            retryAfter = wait > MaxRetryAfter ? MaxRetryAfter : wait;
        }

        return new NotificationDeliveryResult(NotificationDeliveryOutcome.RetryLater, retryAfter, CheckedReason(reason));
    }

    /// <summary>The message will never be sent.</summary>
    /// <param name="reason">A short machine code.</param>
    /// <returns>A <see cref="NotificationDeliveryOutcome.Failed"/> result.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reason"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="reason"/> is not a valid code.</exception>
    public static NotificationDeliveryResult Failed(string reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return new NotificationDeliveryResult(NotificationDeliveryOutcome.Failed, null, CheckedReason(reason));
    }

    /// <summary>The channel deliberately sent nothing.</summary>
    /// <param name="reason">A short machine code, for example <c>audience_not_supported</c>, or <see langword="null"/>.</param>
    /// <returns>A <see cref="NotificationDeliveryOutcome.Skipped"/> result.</returns>
    /// <exception cref="ArgumentException"><paramref name="reason"/> is not a valid code.</exception>
    public static NotificationDeliveryResult Skipped(string? reason = null)
    {
        return new NotificationDeliveryResult(NotificationDeliveryOutcome.Skipped, null, CheckedReason(reason));
    }

    /// <summary>Tells whether a value is a valid <see cref="Reason"/>.</summary>
    /// <param name="reason">The value.</param>
    /// <returns><see langword="true"/> for 1 to <see cref="MaxReasonLength"/> lower case ASCII letters, digits, <c>_</c>, <c>.</c> or <c>-</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="reason"/> is <see langword="null"/>.</exception>
    public static bool IsValidReason(string reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return reason.Length is > 0 and <= MaxReasonLength
            && reason.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c is '_' or '.' or '-');
    }

    /// <summary>Tells whether this result keeps the rules the factories keep.</summary>
    /// <returns>
    /// <see langword="true"/> when the outcome is defined, a delay is set only on a retry and lies within
    /// 0 to <see cref="MaxRetryAfter"/>, and the reason is valid or absent.
    /// </returns>
    public bool IsWellFormed()
    {
        if (!Enum.IsDefined(Outcome))
        {
            return false;
        }

        if (RetryAfter is { } wait
            && (Outcome != NotificationDeliveryOutcome.RetryLater || wait < TimeSpan.Zero || wait > MaxRetryAfter))
        {
            return false;
        }

        return Reason is null || IsValidReason(Reason);
    }

    /// <summary>Refuses a reason that is not a valid code.</summary>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <returns>The same reason.</returns>
    /// <exception cref="ArgumentException">The reason is not a valid code.</exception>
    private static string? CheckedReason(string? reason)
    {
        if (reason is not null && !IsValidReason(reason))
        {
            throw new ArgumentException(
                $"A reason is 1 to {MaxReasonLength} lower case ASCII letters, digits, '_', '.' or '-'.", nameof(reason));
        }

        return reason;
    }
}
