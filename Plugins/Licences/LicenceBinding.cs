using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using Hostpanel.Sdk.Plugins.Enums;

namespace Hostpanel.Sdk.Plugins.Licences;

/// <summary>
/// The address a licence is bound to: a public IP address or a fully qualified host name. Build it with
/// <see cref="TryParse"/>, the one rule the host and every plugin share, so an address the host accepted is never refused
/// for its shape by a plugin, and the reverse. <see cref="Value"/> is normalised: an IP address in its canonical text form,
/// a host name in lower case ASCII without a trailing dot. Neither is a secret.
/// </summary>
/// <param name="Kind">Whether <see cref="Value"/> is an IP address or a host name.</param>
/// <param name="Value">The normalised address.</param>
public sealed record LicenceBinding(LicenceBindingKind Kind, string Value)
{
    /// <summary>The longest host name a binding accepts, in characters (RFC 1035).</summary>
    public const int MaxHostnameLength = 253;

    /// <summary>The longest label of a host name a binding accepts, in characters (RFC 1035).</summary>
    private const int MaxLabelLength = 63;

    /// <summary>
    /// Reads an address a client or an operator typed. An IP address must be a public unicast address: loopback,
    /// unspecified, multicast, link local, private (RFC 1918, RFC 4193), shared (RFC 6598), benchmarking and documentation
    /// ranges are refused, because no vendor licenses software on them. A host name must be fully qualified (at least two
    /// labels, the last not all digits), at most <see cref="MaxHostnameLength"/> characters, each label 1 to 63 letters,
    /// digits or hyphens that neither start nor end with a hyphen; an internationalised name is converted to its ASCII form.
    /// </summary>
    /// <param name="text">The typed address; surrounding white space is ignored.</param>
    /// <param name="binding">The binding when the text is acceptable, otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="text"/> is an acceptable address.</returns>
    public static bool TryParse(string? text, [NotNullWhen(true)] out LicenceBinding? binding)
    {
        binding = null;
        var trimmed = text?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return false;
        }

        if (LooksLikeAnAddress(trimmed))
        {
            if (!IPAddress.TryParse(trimmed, out var address) || !IsPublic(address))
            {
                return false;
            }

            // IPAddress.TryParse also reads the short and octal IPv4 forms ("1.2.3" is 1.2.0.3), which a vendor would bind
            // to another address than the one written. Only the dotted quad it prints back is a licence address.
            if (address.AddressFamily == AddressFamily.InterNetwork
                && !string.Equals(address.ToString(), trimmed, StringComparison.Ordinal))
            {
                return false;
            }

            var canonical = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
            binding = new LicenceBinding(LicenceBindingKind.IpAddress, canonical.ToString());
            return true;
        }

        var hostname = NormaliseHostname(trimmed);
        if (hostname is null)
        {
            return false;
        }

        binding = new LicenceBinding(LicenceBindingKind.Hostname, hostname);
        return true;
    }

    /// <summary>Answers whether an address is a public unicast address a vendor can license.</summary>
    /// <param name="address">The parsed address.</param>
    /// <returns><see langword="true"/> for a public unicast address.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="address"/> is <see langword="null"/>.</exception>
    public static bool IsPublic(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address) || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) || address.Equals(IPAddress.Broadcast))
        {
            return false;
        }

        return address.AddressFamily switch
        {
            AddressFamily.InterNetwork => IsPublicV4(address.GetAddressBytes()),
            AddressFamily.InterNetworkV6 => IsPublicV6(address),
            _ => false,
        };
    }

    /// <summary>Answers whether the bytes of an IPv4 address lie outside every range no vendor licenses.</summary>
    /// <param name="b">The four bytes of the address.</param>
    /// <returns><see langword="true"/> for a public unicast IPv4 address.</returns>
    private static bool IsPublicV4(byte[] b)
    {
        var reserved = b[0] == 0
            || b[0] == 10
            || (b[0] == 100 && b[1] >= 64 && b[1] <= 127)
            || (b[0] == 169 && b[1] == 254)
            || (b[0] == 172 && b[1] >= 16 && b[1] <= 31)
            || (b[0] == 192 && b[1] == 0 && b[2] == 2)
            || (b[0] == 192 && b[1] == 168)
            || (b[0] == 198 && (b[1] == 18 || b[1] == 19))
            || (b[0] == 198 && b[1] == 51 && b[2] == 100)
            || (b[0] == 203 && b[1] == 0 && b[2] == 113)
            || b[0] >= 224;

        return !reserved;
    }

    /// <summary>Answers whether an IPv6 address lies outside every range no vendor licenses.</summary>
    /// <param name="address">The IPv6 address.</param>
    /// <returns><see langword="true"/> for a public unicast IPv6 address.</returns>
    private static bool IsPublicV6(IPAddress address)
    {
        var b = address.GetAddressBytes();
        var uniqueLocal = (b[0] & 0xFE) == 0xFC;
        var documentation = b[0] == 0x20 && b[1] == 0x01 && b[2] == 0x0D && b[3] == 0xB8;

        return !(address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6Multicast || uniqueLocal || documentation);
    }

    /// <summary>
    /// Answers whether text is written as an IP address: it holds a colon, or it is made of digits and dots only. A host
    /// name always has a label that is not all digits, so the two forms never overlap.
    /// </summary>
    /// <param name="text">The trimmed text.</param>
    /// <returns><see langword="true"/> when the text is written as an address.</returns>
    private static bool LooksLikeAnAddress(string text)
    {
        return text.Contains(':', StringComparison.Ordinal) || text.All(c => char.IsAsciiDigit(c) || c == '.');
    }

    /// <summary>Normalises a host name and answers <see langword="null"/> when it is not acceptable.</summary>
    /// <param name="text">The trimmed text.</param>
    /// <returns>The lower case ASCII host name without a trailing dot, or <see langword="null"/>.</returns>
    private static string? NormaliseHostname(string text)
    {
        var name = text.EndsWith('.') ? text[..^1] : text;
        string ascii;
        try
        {
            ascii = new IdnMapping().GetAscii(name).ToLowerInvariant();
        }
        catch (ArgumentException)
        {
            return null;
        }

        if (ascii.Length > MaxHostnameLength)
        {
            return null;
        }

        var labels = ascii.Split('.');
        if (labels.Length < 2 || !labels.All(IsValidLabel) || labels[^1].All(char.IsAsciiDigit))
        {
            return null;
        }

        return ascii;
    }

    /// <summary>Answers whether one label of a host name is acceptable.</summary>
    /// <param name="label">The label.</param>
    /// <returns><see langword="true"/> for 1 to 63 letters, digits or hyphens that neither start nor end with a hyphen.</returns>
    private static bool IsValidLabel(string label)
    {
        return label.Length is > 0 and <= MaxLabelLength
            && label[0] != '-'
            && label[^1] != '-'
            && label.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');
    }
}
