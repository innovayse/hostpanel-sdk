namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>Which names one certificate of a product covers. The values start at 1 and 0 is not valid. New values are only ever appended.</summary>
public enum CertificateCoverage
{
    /// <summary>One fully qualified name (and, when the authority adds it, its <c>www</c> twin).</summary>
    Single = 1,

    /// <summary>Several names listed as subject alternative names, up to the product's maximum.</summary>
    MultiDomain = 2,

    /// <summary>A wildcard name such as <c>*.example.com</c>.</summary>
    Wildcard = 3,
}
