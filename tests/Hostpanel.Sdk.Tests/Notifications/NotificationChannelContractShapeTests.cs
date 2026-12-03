using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;
using Hostpanel.Sdk.Plugins.Notifications;

namespace Hostpanel.Sdk.Tests.Notifications;

/// <summary>Tests of the shapes of the notification channel contract: the message, the recipient, the result, the kinds and the capability.</summary>
public sealed class NotificationChannelContractShapeTests
{
    /// <summary>The moment the test events happened.</summary>
    private static readonly DateTimeOffset At = new(2026, 12, 2, 10, 0, 0, TimeSpan.FromHours(4));

    /// <summary>A valid staff message keeps its members and is stamped in UTC.</summary>
    [Fact]
    public void Create_ValidStaffMessage_KeepsMembersInUtc()
    {
        var message = Staff();

        message.EventId.Should().Be("invoice.paid:42:staff");
        message.Kind.Should().Be(NotificationEventKinds.InvoicePaid);
        message.Audience.Should().Be(NotificationAudience.Staff);
        message.Reference.Should().Be("INV-42");
        message.AdminUrl.Should().Be(new Uri("https://panel.example.com/admin/invoices/42"));
        message.Recipient.Should().BeNull();
        message.OccurredAt.Offset.Should().Be(TimeSpan.Zero);
        message.OccurredAt.Should().Be(At);
    }

    /// <summary>A malformed event id is refused.</summary>
    /// <param name="eventId">A malformed id.</param>
    [Theory]
    [InlineData("")]
    [InlineData("has space")]
    [InlineData("slash/inside")]
    [InlineData("ünicode")]
    public void Create_MalformedEventId_Throws(string eventId)
    {
        var build = () => NotificationMessage.Create(
            eventId, NotificationEventKinds.InvoicePaid, NotificationAudience.Staff, "en", "Invoice paid", null, null, null, null, At);

        build.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("eventId");
    }

    /// <summary>An event id longer than the limit is refused.</summary>
    [Fact]
    public void Create_EventIdTooLong_Throws()
    {
        var build = () => NotificationMessage.Create(
            new string('a', NotificationMessage.MaxEventIdLength + 1),
            NotificationEventKinds.InvoicePaid,
            NotificationAudience.Staff,
            "en",
            "Invoice paid",
            null,
            null,
            null,
            null,
            At);

        build.Should().Throw<ArgumentException>();
    }

    /// <summary>A kind of a later SDK is accepted as long as it has the shape of a kind; a malformed one is refused.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="valid">Whether it has the shape of a kind.</param>
    [Theory]
    [InlineData("order.created", true)]
    [InlineData("future.kind_2", true)]
    [InlineData("a.b.c", true)]
    [InlineData("order", false)]
    [InlineData("Order.Created", false)]
    [InlineData("order..created", false)]
    [InlineData("order.2created", false)]
    [InlineData("order.created ", false)]
    public void Kinds_IsValid_ChecksShapeOnly(string kind, bool valid)
    {
        NotificationEventKinds.IsValid(kind).Should().Be(valid);
    }

    /// <summary>Every kind of the catalogue has the shape of a kind and is listed once.</summary>
    [Fact]
    public void Kinds_All_AreValidAndDistinct()
    {
        NotificationEventKinds.All.Should().OnlyHaveUniqueItems();
        NotificationEventKinds.All.Should().OnlyContain(kind => NotificationEventKinds.IsValid(kind));
    }

    /// <summary>A text with a control character other than a line feed is refused; a line feed is allowed.</summary>
    [Fact]
    public void Create_TextControlCharacters_OnlyLineFeedAllowed()
    {
        var withLineFeed = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.ContactMessage, NotificationAudience.Staff, "en", "a\nb", null, null, null, null, At);
        var withCarriageReturn = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.ContactMessage, NotificationAudience.Staff, "en", "a\r\nb", null, null, null, null, At);
        var blank = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.ContactMessage, NotificationAudience.Staff, "en", "   ", null, null, null, null, At);

        withLineFeed.Should().NotThrow();
        withCarriageReturn.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("text");
        blank.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("text");
    }

    /// <summary>An admin address that is not https, or on a client message, is refused.</summary>
    [Fact]
    public void Create_AdminUrl_MustBeHttpsOnStaffMessage()
    {
        var plainHttp = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.InvoicePaid, NotificationAudience.Staff, "en", "Paid", null,
            new Uri("http://panel.example.com/admin"), null, null, At);
        var withUserInfo = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.InvoicePaid, NotificationAudience.Staff, "en", "Paid", null,
            new Uri("https://user:secret@panel.example.com/admin"), null, null, At);
        var onClient = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.InvoicePaid, NotificationAudience.Client, "en", "Paid", null,
            new Uri("https://panel.example.com/admin"), null, null, At);

        plainHttp.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("adminUrl");
        withUserInfo.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("adminUrl");
        onClient.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("adminUrl");
    }

    /// <summary>A recipient is only carried by a client message.</summary>
    [Fact]
    public void Create_RecipientOnStaffMessage_Throws()
    {
        var recipient = NotificationRecipient.Create(NotificationRecipientKind.Phone, "+15005550006");
        var build = () => NotificationMessage.Create(
            "e1", NotificationEventKinds.InvoicePaid, NotificationAudience.Staff, "en", "Paid", null, null, null, recipient, At);

        build.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("recipient");
    }

    /// <summary>The printed form of a message masks the text and the recipient.</summary>
    [Fact]
    public void ToString_MasksTextAndRecipient()
    {
        var recipient = NotificationRecipient.Create(NotificationRecipientKind.Phone, "+15005550006");
        var message = NotificationMessage.Create(
            "invoice.paid:42:client", NotificationEventKinds.InvoicePaid, NotificationAudience.Client, "en",
            "Jane Doe paid", "INV-42", null, null, recipient, At);

        var printed = message.ToString();

        printed.Should().NotContain("+15005550006");
        printed.Should().NotContain("Jane Doe");
        printed.Should().Contain("invoice.paid:42:client");
        recipient.ToString().Should().NotContain("+15005550006");
    }

    /// <summary>Locales of the plain BCP 47 shape are accepted; others are refused.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("en", true)]
    [InlineData("hy", true)]
    [InlineData("pt-br", true)]
    [InlineData("EN", false)]
    [InlineData("e", false)]
    [InlineData("en_US", false)]
    [InlineData("", false)]
    public void IsValidLocale_ChecksShape(string locale, bool valid)
    {
        NotificationMessage.IsValidLocale(locale).Should().Be(valid);
    }

    /// <summary>A phone recipient must be E.164 and an e-mail recipient must have one at sign.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="address">The address.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData(NotificationRecipientKind.Phone, "+15005550006", true)]
    [InlineData(NotificationRecipientKind.Phone, "15005550006", false)]
    [InlineData(NotificationRecipientKind.Phone, "+05005550006", false)]
    [InlineData(NotificationRecipientKind.Phone, "+1500555000612345", false)]
    [InlineData(NotificationRecipientKind.Email, "jane@example.com", true)]
    [InlineData(NotificationRecipientKind.Email, "jane@@example.com", false)]
    [InlineData(NotificationRecipientKind.Email, "jane doe@example.com", false)]
    [InlineData(NotificationRecipientKind.Email, "@example.com", false)]
    public void Recipient_Create_ChecksShapeOfKind(NotificationRecipientKind kind, string address, bool valid)
    {
        var build = () => NotificationRecipient.Create(kind, address);

        if (valid)
        {
            build.Should().NotThrow();
        }
        else
        {
            build.Should().Throw<ArgumentException>().Which.Message.Should().NotContain(address);
        }
    }

    /// <summary>A retry keeps a wait within range and cuts a longer one to the maximum.</summary>
    [Fact]
    public void RetryLater_CutsLongWaitToMaximum()
    {
        NotificationDeliveryResult.RetryLater(TimeSpan.FromSeconds(30), "rate_limited").RetryAfter
            .Should().Be(TimeSpan.FromSeconds(30));
        NotificationDeliveryResult.RetryLater(TimeSpan.FromDays(2)).RetryAfter
            .Should().Be(NotificationDeliveryResult.MaxRetryAfter);
    }

    /// <summary>A negative wait is refused.</summary>
    [Fact]
    public void RetryLater_NegativeWait_Throws()
    {
        var build = () => NotificationDeliveryResult.RetryLater(TimeSpan.FromSeconds(-1));

        build.Should().Throw<ArgumentOutOfRangeException>();
    }

    /// <summary>A reason that is not a short lower case code is refused.</summary>
    /// <param name="reason">A malformed reason.</param>
    [Theory]
    [InlineData("")]
    [InlineData("Rate limited")]
    [InlineData("token=abc")]
    public void Failed_MalformedReason_Throws(string reason)
    {
        var build = () => NotificationDeliveryResult.Failed(reason);

        build.Should().Throw<ArgumentException>();
    }

    /// <summary>Results built by the factories are well formed; a hand built one with a delay on a non-retry is not.</summary>
    [Fact]
    public void IsWellFormed_FactoriesYes_HandBuiltDelayOnDeliveredNo()
    {
        NotificationDeliveryResult.Delivered().IsWellFormed().Should().BeTrue();
        NotificationDeliveryResult.RetryLater(TimeSpan.FromMinutes(1), "busy").IsWellFormed().Should().BeTrue();
        NotificationDeliveryResult.Failed("invalid_recipient").IsWellFormed().Should().BeTrue();
        NotificationDeliveryResult.Skipped("audience_not_supported").IsWellFormed().Should().BeTrue();

        new NotificationDeliveryResult(NotificationDeliveryOutcome.Delivered, TimeSpan.FromMinutes(1)).IsWellFormed()
            .Should().BeFalse();
        new NotificationDeliveryResult((NotificationDeliveryOutcome)0).IsWellFormed().Should().BeFalse();
        new NotificationDeliveryResult(NotificationDeliveryOutcome.Failed, null, "Bad Reason").IsWellFormed().Should().BeFalse();
    }

    /// <summary>The enum values are fixed, since the host stores them.</summary>
    [Fact]
    public void EnumValues_AreFixed()
    {
        ((int)NotificationAudience.Staff).Should().Be(1);
        ((int)NotificationAudience.Client).Should().Be(2);
        ((int)NotificationDeliveryOutcome.Delivered).Should().Be(1);
        ((int)NotificationDeliveryOutcome.RetryLater).Should().Be(2);
        ((int)NotificationDeliveryOutcome.Failed).Should().Be(3);
        ((int)NotificationDeliveryOutcome.Skipped).Should().Be(4);
        ((int)NotificationRecipientKind.Phone).Should().Be(1);
        ((int)NotificationRecipientKind.Email).Should().Be(2);
    }

    /// <summary>The capability has its manifest name.</summary>
    [Fact]
    public void Capability_HasManifestName()
    {
        PluginCapabilities.NotificationChannel.Should().Be("notificationChannel");
    }

    /// <summary>Builds the staff message most tests start from.</summary>
    /// <returns>The message.</returns>
    private static NotificationMessage Staff()
    {
        return NotificationMessage.Create(
            "invoice.paid:42:staff",
            NotificationEventKinds.InvoicePaid,
            NotificationAudience.Staff,
            "en",
            "Invoice INV-42 was paid.",
            "INV-42",
            new Uri("https://panel.example.com/admin/invoices/42"),
            null,
            null,
            At);
    }
}
