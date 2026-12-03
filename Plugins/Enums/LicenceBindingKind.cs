namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>What a licence is bound to. The values start at 1 and 0 is not valid. New values are only ever appended.</summary>
public enum LicenceBindingKind
{
    /// <summary>A public IPv4 or IPv6 address of the server the licensed software runs on.</summary>
    IpAddress = 1,

    /// <summary>A fully qualified host name of the server the licensed software runs on.</summary>
    Hostname = 2,
}
