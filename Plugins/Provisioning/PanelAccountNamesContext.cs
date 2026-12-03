using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>Input for <see cref="IProvisioningPanelAccountRulesPlugin.CheckAccountNamesAsync"/>.</summary>
/// <param name="Username">The account user name to check, or <see langword="null"/> when only the domain is checked.</param>
/// <param name="DomainName">The primary domain to check, or <see langword="null"/> when only the user name is checked.</param>
/// <param name="Use">Whether the names are for an account still to be created or for one that already exists.</param>
public sealed record PanelAccountNamesContext(string? Username, string? DomainName, PanelAccountNameUse Use);
