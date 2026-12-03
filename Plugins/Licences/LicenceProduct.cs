using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>A licence product the vendor sells to the reseller account, as <see cref="ILicenceProviderPlugin.ListLicenceProductsAsync"/> lists it.</summary>
/// <param name="Id">The vendor's id of the product. Not empty and unique in the listing. The host stores it on its own product and sends it back in <see cref="LicenceIssueContext.ProductId"/>.</param>
/// <param name="Name">The product's display name, for the operator. Not empty.</param>
/// <param name="Bindings">The kinds of address the product can be bound to. Not empty and without repeats.</param>
public sealed record LicenceProduct(string Id, string Name, IReadOnlyList<LicenceBindingKind> Bindings);
