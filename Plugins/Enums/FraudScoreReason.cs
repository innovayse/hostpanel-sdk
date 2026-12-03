namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// Why a scoring service rated a request as it did, in the host's terms. The values are explicit and new ones are appended,
/// so a host that does not know a newer value ignores it; zero is not a value.
/// </summary>
public enum FraudScoreReason
{
    /// <summary>The service rated the request as high risk as a whole, for example through a rule of the operator's account.</summary>
    HighRisk = 1,

    /// <summary>The IP address is a known anonymizer: a public or residential proxy, a VPN, a Tor exit node or a hosting network.</summary>
    AnonymousIp = 2,
}
