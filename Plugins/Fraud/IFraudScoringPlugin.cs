namespace Hostpanel.Sdk.Plugins.Fraud;

/// <summary>
/// Optional contract for a plugin that lists the <see cref="Manifest.PluginCapabilities.FraudScoring"/> capability: it rates
/// how risky a registration or an order looks before the host creates it, with an external scoring service. Any plugin type
/// may carry it. The host's own signals always decide as well: the answer is added to them, and a missing answer leaves
/// them to decide alone, so the host never depends on a scoring service to let a request through.
/// </summary>
/// <remarks>
/// The rules a plugin keeps:
/// <list type="bullet">
/// <item><description>Send the service only what it needs. The context carries more than most services use; a plugin
/// that can score from the domain of the e-mail address does not send the address, and one whose service takes a hash
/// sends the hash.</description></item>
/// <item><description>A service that is not set up, cannot be reached, times out, refuses the credentials or answers
/// something unreadable is answered with <see langword="null"/>, never with a guessed score and never with an exception.
/// The host treats an exception the same way, but logs it as a broken plugin.</description></item>
/// <item><description>The call is on the request path of a sign-up or a checkout, so keep it short. The host also cancels
/// the token after its own time limit.</description></item>
/// <item><description>The text of the service, the IP address and the e-mail address are never put in a log line, an
/// exception message or the result.</description></item>
/// </list>
/// </remarks>
public interface IFraudScoringPlugin
{
    /// <summary>Rates one registration or order that is about to be created.</summary>
    /// <param name="context">What is being checked.</param>
    /// <param name="ct">Cancellation token; cancelled when the host stops waiting.</param>
    /// <returns>The rating of the service, or <see langword="null"/> when there is none to give.</returns>
    Task<FraudScore?> ScoreAsync(FraudScoringContext context, CancellationToken ct);
}
