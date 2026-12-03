namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// What a user name is checked for by <see cref="Provisioning.IProvisioningPanelAccountRulesPlugin.CheckAccountNamesAsync"/>.
/// The values start at 1 and 0 is not valid.
/// </summary>
public enum PanelAccountNameUse
{
    /// <summary>The name of an account the panel is still to create: the panel's full rules for a new account apply.</summary>
    NewAccount = 1,

    /// <summary>
    /// The name of an account that already exists on the panel, entered so the host can address it. Looser than
    /// <see cref="NewAccount"/>: an account made by another tool or an older panel version may carry a name the panel would
    /// no longer create, and only a name the panel could never hold, or one that is unsafe to send, is refused.
    /// </summary>
    ExistingAccount = 2,
}
