using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Manifest;

namespace Hostpanel.Sdk.Plugins.Provisioning;

/// <summary>
/// A hosting control panel that has reseller accounts: accounts that may themselves create and own user accounts. It
/// extends <see cref="IProvisioningPanelPlugin"/>, which does not change, so a panel plugin built on an earlier version
/// loads and runs as before and has no reseller operations. The host checks <c>plugin is IProvisioningPanelResellerPlugin</c>
/// at run time and the manifest lists <see cref="PluginCapabilities.ProvisioningPanelReseller"/>; for a plugin that does not
/// implement it the host never asks for a reseller. A reseller account is suspended, unsuspended, terminated, re-packaged,
/// signed in to and read with the operations of <see cref="IProvisioningPanelPlugin"/>, by its reference, like any account.
/// </summary>
/// <remarks>
/// The rules of <see cref="IProvisioningPanelPlugin"/> hold here. The create is idempotent on the user name, and a repeat
/// after a success answers <see cref="PanelOperationOutcome.AlreadyApplied"/> with the same reference. When the panel holds
/// the user name as an ordinary account the create grants it reseller rights, the state the call asks for, and when it
/// cannot it answers <c>Refused</c>; it never leaves an ordinary account in place of the reseller and answers a success.
/// The <c>Level</c> of the context is ignored by these methods: they always mean <see cref="PanelAccountLevel.Reseller"/>.
/// </remarks>
public interface IProvisioningPanelResellerPlugin : IProvisioningPanelPlugin
{
    /// <summary>Creates a reseller account, or makes the account of the same user name a reseller.</summary>
    /// <param name="context">The server, service, client, package, domain, user name and initial password.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Created, already existing or refused; the reference to keep is in the result.</returns>
    Task<PanelCreateResult> CreateResellerAsync(PanelCreateAccountContext context, CancellationToken ct);

    /// <summary>
    /// Lists the reseller accounts the panel holds, one page per call. Read only. Following
    /// <see cref="PanelAccountListResult.NextCursor"/> to the end returns every reseller exactly once.
    /// </summary>
    /// <param name="context">The server and the cursor of the page wanted.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A page, <c>NotSupported</c> or <c>Refused</c>.</returns>
    Task<PanelAccountListResult> ListResellersAsync(PanelListAccountsContext context, CancellationToken ct);
}
