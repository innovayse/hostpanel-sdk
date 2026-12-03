namespace Hostpanel.Sdk.Plugins.Certificates;

/// <summary>
/// Input for <see cref="IProvisioningCertificatePlugin.RenewAsync"/>: a new order, keyed like any order by
/// <see cref="CertificateOrderContext.ServiceReference"/>, linked to the order it renews so the authority can carry over the
/// remaining validity and completed validation where it does.
/// </summary>
/// <param name="Order">The new order. Its service reference differs from the one of the order it renews.</param>
/// <param name="PreviousProvisioningRef">The authority's reference of the order being renewed.</param>
public sealed record CertificateRenewContext(CertificateOrderContext Order, string PreviousProvisioningRef);
