namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>
/// The answer of <see cref="IProvisioningPanelAccountRulesPlugin.CheckAccountNamesAsync"/>: whether the panel would take
/// each name. A name the context did not carry is not checked and reads accepted. It carries no reason text: the host shows
/// its own fixed sentence for a refused user name or domain, so no panel wording reaches an operator.
/// </summary>
/// <param name="UsernameAccepted"><see langword="true"/> when the user name is accepted or was not given.</param>
/// <param name="DomainAccepted"><see langword="true"/> when the domain is accepted or was not given.</param>
public sealed record PanelAccountNamesCheck(bool UsernameAccepted, bool DomainAccepted)
{
    /// <summary>Gets the answer that accepts both names.</summary>
    public static PanelAccountNamesCheck Accepted { get; } = new(true, true);
}
