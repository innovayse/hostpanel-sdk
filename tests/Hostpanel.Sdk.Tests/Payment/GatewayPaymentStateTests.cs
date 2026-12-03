using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Payment;

namespace Hostpanel.Sdk.Tests.Payment;

/// <summary>Pins the values of <see cref="GatewayPaymentState"/>, which a host stores and a plugin built on an earlier version relies on.</summary>
public sealed class GatewayPaymentStateTests
{
    /// <summary>The released values keep their numbers and <c>Reversed</c> is added after them, so nothing is renumbered.</summary>
    [Fact]
    public void States_KeepTheirReleasedValues_AndReversedIsAddedLast()
    {
        Enum.GetNames<GatewayPaymentState>().Should().Equal("Pending", "Paid", "Declined", "Reversed");
        ((int)GatewayPaymentState.Pending).Should().Be(0);
        ((int)GatewayPaymentState.Paid).Should().Be(1);
        ((int)GatewayPaymentState.Declined).Should().Be(2);
        ((int)GatewayPaymentState.Reversed).Should().Be(3);
    }

    /// <summary>A reversed status carries the gateway's reason as its raw status and no transaction id, like a declined one.</summary>
    [Fact]
    public void ReversedStatus_CarriesTheRawReason()
    {
        var status = new GatewayPaymentStatus(GatewayPaymentState.Reversed, null, "charged_back");

        status.State.Should().Be(GatewayPaymentState.Reversed);
        status.TransactionId.Should().BeNull();
        status.RawStatus.Should().Be("charged_back");
    }
}
