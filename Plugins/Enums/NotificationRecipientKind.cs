namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>What kind of address a <see cref="Notifications.NotificationRecipient"/> holds. Values start at 1; 0 is not a kind.</summary>
public enum NotificationRecipientKind
{
    /// <summary>A mobile phone number in E.164 form, for example <c>+15005550006</c>.</summary>
    Phone = 1,

    /// <summary>An e-mail address.</summary>
    Email = 2,
}
