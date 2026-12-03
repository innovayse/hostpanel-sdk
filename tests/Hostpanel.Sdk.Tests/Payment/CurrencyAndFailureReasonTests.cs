using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Payment;

namespace Hostpanel.Sdk.Tests.Payment;

/// <summary>Tests of <see cref="PaymentInstruction.Currency"/> and <see cref="GatewayPaymentStatus.FailureReason"/>.</summary>
public sealed class CurrencyAndFailureReasonTests
{
    /// <summary>An instruction built the old way carries no currency, so a plugin falls back to its configured one.</summary>
    [Fact]
    public void PaymentInstruction_BuiltTheOldWay_HasNoCurrency()
    {
        var instruction = new PaymentInstruction("order-1", 1000, "https://host.example/return", null, null);

        instruction.Currency.Should().BeNull();
    }

    /// <summary>An instruction built with a currency carries it.</summary>
    [Fact]
    public void PaymentInstruction_BuiltWithCurrency_CarriesIt()
    {
        var instruction = new PaymentInstruction("order-1", 1000, "https://host.example/return", null, null) { Currency = "978" };

        instruction.Currency.Should().Be("978");
    }

    /// <summary>A refund instruction built with the positional constructor alone has no currency.</summary>
    [Fact]
    public void RefundInstruction_BuiltTheOldWay_HasNoCurrency()
    {
        var instruction = new RefundInstruction("order-1", 500, "refund-a", 0);

        instruction.Currency.Should().BeNull();
    }

    /// <summary>A refund instruction built with a currency carries it, and a copy keeps it.</summary>
    [Fact]
    public void RefundInstruction_BuiltWithCurrency_CarriesIt()
    {
        var instruction = new RefundInstruction("order-1", 500, "refund-a", 0) { Currency = "978" };

        instruction.Currency.Should().Be("978");
        (instruction with { RefundId = "refund-b" }).Currency.Should().Be("978");
    }

    /// <summary>A status built with the positional constructor of earlier versions has no failure reason.</summary>
    [Fact]
    public void GatewayPaymentStatus_BuiltTheOldWay_HasNoFailureReason()
    {
        var status = new GatewayPaymentStatus(GatewayPaymentState.Declined, null, "failed", 1000, "840");

        status.FailureReason.Should().BeNull();
    }

    /// <summary>A status built with a reason carries it and takes part in equality.</summary>
    [Fact]
    public void GatewayPaymentStatus_WithReason_CarriesItAndComparesByIt()
    {
        var declined = new GatewayPaymentStatus(GatewayPaymentState.Declined, null, "failed")
        {
            FailureReason = PaymentFailureReason.InsufficientFunds,
        };
        var other = declined with { FailureReason = PaymentFailureReason.Declined };

        declined.FailureReason.Should().Be(PaymentFailureReason.InsufficientFunds);
        declined.Should().NotBe(other);
    }

    /// <summary>Every reason is a defined value of at least 1, so 0 never means a reason.</summary>
    [Fact]
    public void PaymentFailureReason_ValuesStartAtOne()
    {
        Enum.GetValues<PaymentFailureReason>().Should().OnlyContain(r => (int)r >= 1);
    }
}
