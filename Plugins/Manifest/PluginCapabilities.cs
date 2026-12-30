namespace Hostpanel.Sdk.Plugins.Manifest;

/// <summary>
/// The capability names a plugin may list in the <c>capabilities</c> field of its manifest. The list lets the
/// admin and the client portal show what a plugin can do without activating it; it must agree with the
/// interfaces the plugin class really implements.
/// </summary>
public static class PluginCapabilities
{
    /// <summary>
    /// The payment plugin also implements <see cref="Hostpanel.Sdk.Plugins.Payment.IPaymentReturnPlugin"/>, which
    /// completes a payment from the parameters of the return request.
    /// </summary>
    public const string PaymentReturn = "paymentReturn";

    /// <summary>The payment plugin also implements <see cref="Hostpanel.Sdk.Plugins.StoredCredentials.IStoredCredentialPlugin"/>.</summary>
    public const string StoredCredentials = "storedCredentials";

    /// <summary>The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelPlugin"/>, the account operations of a hosting control panel.</summary>
    public const string ProvisioningPanel = "provisioningPanel";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelLoginPlugin"/>, which tells the host
    /// how a client signs in to an account. It needs <see cref="ProvisioningPanel"/> as well.
    /// </summary>
    public const string ProvisioningPanelLogin = "provisioningPanelLogin";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelPackagesPlugin"/>, which lists
    /// the packages a server offers with their limits. It needs <see cref="ProvisioningPanel"/> as well.
    /// </summary>
    public const string ProvisioningPanelPackages = "provisioningPanelPackages";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelAccountPlugin"/>, which reads
    /// one account by its reference. It needs <see cref="ProvisioningPanel"/> as well.
    /// </summary>
    public const string ProvisioningPanelAccount = "provisioningPanelAccount";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelAccountRulesPlugin"/>,
    /// which tells the host whether the panel would take a user name and a domain, so the host refuses one when it is saved
    /// instead of when the account is provisioned. It needs <see cref="ProvisioningPanel"/> as well.
    /// </summary>
    public const string ProvisioningPanelAccountRules = "provisioningPanelAccountRules";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelResellerPlugin"/>,
    /// which creates and lists reseller accounts. It needs <see cref="ProvisioningPanel"/> as well.
    /// </summary>
    public const string ProvisioningPanelReseller = "provisioningPanelReseller";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Provisioning.IProvisioningPanelReinstallPlugin"/>,
    /// which reinstalls an account from its package. It needs <see cref="ProvisioningPanel"/> as well.
    /// </summary>
    public const string ProvisioningPanelReinstall = "provisioningPanelReinstall";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerPlugin"/>, the
    /// operations of a virtual server or cloud platform. The plugin type stays <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.Provisioning"/>:
    /// a virtual server is a service provisioned on a server the host knows, like a hosting account.
    /// </summary>
    public const string VirtualServer = "virtualServer";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Certificates.IProvisioningCertificatePlugin"/>,
    /// the operations of a certificate authority. The plugin type stays <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.Provisioning"/>:
    /// a certificate is a service provisioned on an authority account the host knows as a server.
    /// </summary>
    public const string Certificate = "certificate";

    /// <summary>
    /// The certificate plugin's authority can revoke an issued certificate, so
    /// <see cref="Hostpanel.Sdk.Plugins.Certificates.IProvisioningCertificatePlugin.RevokeAsync"/> is supported. A host shows the
    /// revoke action and may revoke on termination only for a plugin that declares it; for any other certificate plugin it
    /// hides the action, termination only cancels, and the plugin answers <c>NotSupported</c> from <c>RevokeAsync</c>. It needs
    /// <see cref="Certificate"/> as well. Since 3.19.0.
    /// </summary>
    public const string CertificateRevoke = "certificateRevoke";

    /// <summary>
    /// The provisioning plugin also implements <see cref="Hostpanel.Sdk.Plugins.Licences.ILicenceProviderPlugin"/>, the
    /// operations of a software licence vendor: issue, read, rebind, suspend, unsuspend and cancel a licence bound to an IP
    /// address or a host name. The plugin type stays <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.Provisioning"/>: a
    /// licence is a service provisioned against a reseller account the host keeps as a server, like a hosting account.
    /// </summary>
    public const string Licence = "licence";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarOperationsPlugin"/>, the domain operations of a registrar.</summary>
    public const string RegistrarOperations = "registrarOperations";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarEmailForwardingPlugin"/>, e-mail forwarding for its domains.</summary>
    public const string RegistrarEmailForwarding = "registrarEmailForwarding";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarDnsManagementPlugin"/>, the DNS management switch.</summary>
    public const string RegistrarDnsManagement = "registrarDnsManagement";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarWhoisPlugin"/>, the WHOIS lookup.</summary>
    public const string RegistrarWhois = "registrarWhois";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarChildNameserversPlugin"/>, the child nameserver hosts of a domain.</summary>
    public const string RegistrarChildNameservers = "registrarChildNameservers";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarDnssecPlugin"/>, the DNSSEC delegation signer records of a domain.</summary>
    public const string RegistrarDnssec = "registrarDnssec";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarRestorePlugin"/>, the restore of a domain from redemption.</summary>
    public const string RegistrarRestore = "registrarRestore";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarDomainListPlugin"/>, the listing of the domains an account holds, for import.</summary>
    public const string RegistrarDomainList = "registrarDomainList";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarSuggestionsPlugin"/>, domain name suggestions.</summary>
    public const string RegistrarSuggestions = "registrarSuggestions";

    /// <summary>The registrar plugin also implements <see cref="Hostpanel.Sdk.Plugins.Registrar.IRegistrarBalancePlugin"/>, the balance of the registrar account.</summary>
    public const string RegistrarBalance = "registrarBalance";

    /// <summary>The virtual server plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerListPlugin"/>, the listing of the servers a platform holds, for reconciliation.</summary>
    public const string VirtualServerList = "virtualServerList";

    /// <summary>
    /// The virtual server plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerLocationPlugin"/>,
    /// the catalogue of the locations a server can be created in. It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerLocations = "virtualServerLocations";

    /// <summary>
    /// The virtual server plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerSnapshotPlugin"/>,
    /// the snapshots of a server. It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerSnapshots = "virtualServerSnapshots";

    /// <summary>
    /// The virtual server plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerBackupPlugin"/>,
    /// the backups of a server. It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerBackups = "virtualServerBackups";

    /// <summary>
    /// The virtual server plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerFirewallPlugin"/>,
    /// the firewall rules of a server. It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerFirewall = "virtualServerFirewall";

    /// <summary>
    /// The virtual server plugin promises that <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerPlugin.CreateConsoleSessionAsync"/>
    /// is supported, so the host shows the console action up front. A plugin that does not declare it may still answer
    /// <see cref="Hostpanel.Sdk.Plugins.Enums.PanelOperationOutcome.NotSupported"/> when the call is made. It needs
    /// <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerConsole = "virtualServerConsole";

    /// <summary>
    /// The virtual server plugin needs an SSH public key on every create: the platform gives root no password, so
    /// <see cref="Hostpanel.Sdk.Plugins.VirtualServers.VirtualServerCreateContext.SshPublicKey"/> is the only way in. The host
    /// asks the client or the admin for a key before it orders or creates such a server, never sends a create without one, and
    /// expects <see cref="Hostpanel.Sdk.Plugins.VirtualServers.VirtualServerInstance.SshKeyOnly"/> in the answer. A plugin
    /// that declares it refuses a create without a key with <see cref="Hostpanel.Sdk.Plugins.Enums.PanelRefusalReason.Other"/>.
    /// It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerSshKeyRequired = "virtualServerSshKeyRequired";

    /// <summary>
    /// The virtual server plugin also implements <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerPowerOffPlugin"/>,
    /// a hard power off next to the graceful stop. It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerPowerOff = "virtualServerPowerOff";

    /// <summary>
    /// The virtual server plugin also implements
    /// <see cref="Hostpanel.Sdk.Plugins.VirtualServers.IVirtualServerScheduledTerminatePlugin"/>: its platform may remove a
    /// terminated server only at a later date, which the plugin answers. It needs <see cref="VirtualServer"/> as well.
    /// </summary>
    public const string VirtualServerScheduledTerminate = "virtualServerScheduledTerminate";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.Endpoints.IPluginEndpoints"/>, so the host serves the plugin's declared
    /// <c>api</c> routes and its <c>ui</c> pages, menus and slots. An <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.App"/>
    /// plugin is served without declaring it, and for it the host opens the client and admin routes, the pages and the
    /// slots. For any other plugin type the capability currently opens only the public callback routes
    /// (<c>api.callbacks</c>); its client and admin routes, pages and slots are not served yet.
    /// </summary>
    public const string Endpoints = "endpoints";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.Tax.ITaxPlugin"/>, so the host can ask it to calculate the tax of an invoice. A plugin
    /// of type <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.Tax"/> is a tax plugin without declaring it; the capability is
    /// for a plugin of another type that also offers tax, for example a payment gateway whose provider calculates tax.
    /// </summary>
    public const string Tax = "tax";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.Fraud.IFraudScoringPlugin"/>, so the host can ask it to rate a registration or an
    /// order before it is created. There is no plugin type of its own: a scoring service is usually an
    /// <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.App"/> plugin that also has admin pages of its own.
    /// </summary>
    public const string FraudScoring = "fraudScoring";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.Notifications.INotificationChannelPlugin"/>, so the host can send it the business
    /// events staff chose for it, from its outbox, with retries. There is no plugin type of its own: a channel is usually an
    /// <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.App"/> plugin that also has a test route of its own.
    /// </summary>
    public const string NotificationChannel = "notificationChannel";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.Accounting.IAccountingSyncPlugin"/>, so the host delivers billing document events
    /// to it through its outbox, and its admin-area calls may read billing documents through
    /// <see cref="Hostpanel.Sdk.Plugins.Host.IPluginHostBillingDocumentsApi"/>. Since 3.19.0.
    /// </summary>
    public const string AccountingSync = "accountingSync";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.SignIn.ISignInPlugin"/>, so the host offers sign-in with the plugin's provider on
    /// its login and profile pages and runs the flow around it. Since 3.19.0.
    /// </summary>
    public const string SignIn = "signIn";

    /// <summary>
    /// Any plugin type may declare it. It means the plugin class also implements
    /// <see cref="Hostpanel.Sdk.Plugins.Fulfilment.IFulfilmentPlugin"/>, so the host tells it about paid, refunded and lapsed
    /// digital invoices. A plugin of type <see cref="Hostpanel.Sdk.Plugins.Enums.PluginType.Fulfilment"/> is told without
    /// declaring it; the capability is for a plugin of another type that also delivers what it sells. Since 3.24.0.
    /// </summary>
    public const string Fulfilment = "fulfilment";
}
