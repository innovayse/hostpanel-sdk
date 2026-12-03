using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Payment;
using Hostpanel.Sdk.Tests.Fakes;

namespace Hostpanel.Sdk.Tests.Payment;

/// <summary>Tests of the optional <see cref="IPaymentRefundStatePlugin"/> capability and <see cref="PaymentRefundResult"/>.</summary>
public sealed class PaymentRefundStatePluginTests
{
    /// <summary>A plugin written before the capability is not a refund state plugin, so it refunds as before.</summary>
    [Fact]
    public void LegacyPlugin_IsNotARefundStatePlugin()
    {
        IPaymentPlugin plugin = new LegacyPaymentPlugin();

        plugin.Should().NotBeAssignableTo<IPaymentRefundStatePlugin>();
    }

    /// <summary>A refund state plugin is still a payment plugin.</summary>
    [Fact]
    public void RefundStatePlugin_IsAPaymentPlugin()
    {
        typeof(IPaymentPlugin).IsAssignableFrom(typeof(IPaymentRefundStatePlugin)).Should().BeTrue();
    }

    /// <summary>A repeated refund id answers the same reference and starts nothing new; it completes once settled.</summary>
    [Fact]
    public async Task StartRefundAsync_RepeatedId_IsIdempotent_AndCompletesLater()
    {
        var plugin = new PendingRefundPaymentPlugin();
        var instruction = new RefundInstruction("order-1", 500, "refund-a", 0);

        var first = await plugin.StartRefundAsync(instruction, CancellationToken.None);
        var second = await plugin.StartRefundAsync(instruction, CancellationToken.None);
        plugin.Settle(first.GatewayReference);
        var later = await plugin.GetRefundStateAsync(instruction, first.GatewayReference, CancellationToken.None);

        first.State.Should().Be(PaymentRefundState.Pending);
        first.ClaimUrl.Should().NotBeNull();
        second.GatewayReference.Should().Be(first.GatewayReference);
        plugin.StartedRefunds.Should().Be(1);
        later.State.Should().Be(PaymentRefundState.Completed);
        later.GatewayReference.Should().Be(first.GatewayReference);
    }

    /// <summary>A claim link must be absolute HTTPS without user info.</summary>
    /// <param name="link">The link.</param>
    [Theory]
    [InlineData("http://pay.example.com/claim")]
    [InlineData("https://user:secret@pay.example.com/claim")]
    [InlineData("ftp://pay.example.com/claim")]
    public void Pending_UnacceptableClaimUrl_Throws(string link)
    {
        var act = () => PaymentRefundResult.Pending("ref-1", new Uri(link));

        act.Should().Throw<ArgumentException>();
    }

    /// <summary>A claim link longer than the limit is refused.</summary>
    [Fact]
    public void Pending_TooLongClaimUrl_Throws()
    {
        var link = new Uri("https://pay.example.com/" + new string('a', PaymentRefundResult.MaxClaimUrlLength));

        var act = () => PaymentRefundResult.Pending("ref-1", link);

        act.Should().Throw<ArgumentException>();
    }

    /// <summary>Every factory refuses an empty or too long reference.</summary>
    [Fact]
    public void Factories_BadReference_Throw()
    {
        var tooLong = new string('r', PaymentRefundResult.MaxGatewayReferenceLength + 1);

        ((Action)(() => PaymentRefundResult.Completed(" "))).Should().Throw<ArgumentException>();
        ((Action)(() => PaymentRefundResult.Pending(""))).Should().Throw<ArgumentException>();
        ((Action)(() => PaymentRefundResult.Failed(" "))).Should().Throw<ArgumentException>();
        ((Action)(() => PaymentRefundResult.Completed(tooLong))).Should().Throw<ArgumentException>();
    }

    /// <summary>The state values start at 1 and 0 is not a state.</summary>
    [Fact]
    public void PaymentRefundState_ValuesStartAtOne()
    {
        Enum.GetValues<PaymentRefundState>().Select(v => (int)v).Should().Equal(1, 2, 3);
        Enum.IsDefined((PaymentRefundState)0).Should().BeFalse();
    }
}
