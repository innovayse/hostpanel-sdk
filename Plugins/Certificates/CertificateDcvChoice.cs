using Hostpanel.Sdk.Plugins.Diagnostics;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>The domain control validation the client chose for an order. The approver address is personal data and prints masked.</summary>
/// <param name="Method">How control of each name is proven.</param>
/// <param name="ApproverEmail">
/// The approver address for <see cref="CertificateDcvMethod.Email"/>, otherwise <see langword="null"/>. It applies to every
/// name that <see cref="ApproverEmails"/> does not list, so an order whose names share one approver needs nothing else.
/// </param>
public sealed partial record CertificateDcvChoice(CertificateDcvMethod Method, [property: SecretMember] string? ApproverEmail)
{
    /// <summary>
    /// Gets the approver address chosen per name for <see cref="CertificateDcvMethod.Email"/>, keyed by the name (the common
    /// name or a SAN, in lower case ASCII), or <see langword="null"/> when every name uses <see cref="ApproverEmail"/>. A name
    /// the map does not list uses <see cref="ApproverEmail"/>. A plugin whose authority takes one approver per name sends these;
    /// one that takes a single approver for the order uses <see cref="ApproverEmail"/>. Printed masked. Optional and null by
    /// default, so a caller built on an earlier version still compiles. Since 3.19.0.
    /// </summary>
    [SecretMember]
    public IReadOnlyDictionary<string, string>? ApproverEmails { get; init; }

    /// <summary>
    /// Gets the approver address for one name: its entry in <see cref="ApproverEmails"/>, otherwise
    /// <see cref="ApproverEmail"/>. Names compare without regard to case, as DNS names do.
    /// </summary>
    /// <param name="name">The common name or a SAN of the order.</param>
    /// <returns>The approver address, or <see langword="null"/> when none was chosen.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public string? ApproverEmailFor(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (ApproverEmails is null)
        {
            return ApproverEmail;
        }

        foreach (var entry in ApproverEmails)
        {
            if (string.Equals(entry.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry.Value;
            }
        }

        return ApproverEmail;
    }
}
