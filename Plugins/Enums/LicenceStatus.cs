namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>The state of a licence as the vendor reports it. The values start at 1 and 0 is not valid. New values are only ever appended.</summary>
public enum LicenceStatus
{
    /// <summary>The licence is valid and the licensed software runs on the bound address.</summary>
    Active = 1,

    /// <summary>The vendor accepted the order and has not activated the licence yet.</summary>
    Pending = 2,

    /// <summary>The licence is suspended: it still exists, but the licensed software does not run.</summary>
    Suspended = 3,

    /// <summary>The licence reached the end of its term and was not renewed.</summary>
    Expired = 4,

    /// <summary>The licence is cancelled; the address is free for a new licence.</summary>
    Cancelled = 5,
}
