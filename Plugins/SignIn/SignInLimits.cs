namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>Lengths the host stores for sign-in values. Since 3.19.0.</summary>
public static class SignInLimits
{
    /// <summary>The longest <see cref="ISignInPlugin.ProviderKey"/>.</summary>
    public const int MaxProviderKeyLength = 32;

    /// <summary>The longest <see cref="ExternalIdentity.Subject"/>.</summary>
    public const int MaxSubjectLength = 255;

    /// <summary>The longest <see cref="ExternalIdentity.Email"/>.</summary>
    public const int MaxEmailLength = 254;

    /// <summary>The longest given or family name; the host truncates longer ones.</summary>
    public const int MaxNameLength = 100;
}
