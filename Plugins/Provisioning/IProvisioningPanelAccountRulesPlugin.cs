using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>
/// A hosting control panel that can tell the host, before any account is provisioned, whether it would take a user name and
/// a primary domain. The host asks it where an operator saves a new account name or renames one, so a name the panel would
/// refuse fails at save time instead of when the provisioning runs. It extends <see cref="IProvisioningPanelPlugin"/>, which
/// does not change, so a panel plugin built on an earlier version loads and runs as before and the host accepts every name
/// for it, leaving the refusal to the provisioning call. The host checks <c>plugin is IProvisioningPanelAccountRulesPlugin</c>
/// at run time and the manifest lists <see cref="PluginCapabilities.ProvisioningPanelAccountRules"/>.
/// </summary>
/// <remarks>
/// The check is the panel's fixed rules and nothing else: it gets no server and must not contact the panel, so it is fast,
/// safe to repeat and answers the same for the same input. Whether a name is already taken on a server is not part of it;
/// the create answers that. A plugin applies the same rules here as in
/// <see cref="IProvisioningPanelPlugin.CreateAccountAsync"/>, so a name accepted here is never refused as
/// <see cref="Enums.PanelRefusalReason.UsernameInvalid"/> or <see cref="Enums.PanelRefusalReason.DomainInvalid"/> there for
/// its form. It never throws for a malformed name: that is an answer.
/// </remarks>
public interface IProvisioningPanelAccountRulesPlugin : IProvisioningPanelPlugin
{
    /// <summary>Checks a user name and a primary domain against the panel's rules.</summary>
    /// <param name="context">The names and what they are for; a <see langword="null"/> name is not checked.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Whether each name is accepted.</returns>
    Task<PanelAccountNamesCheck> CheckAccountNamesAsync(PanelAccountNamesContext context, CancellationToken ct);
}
