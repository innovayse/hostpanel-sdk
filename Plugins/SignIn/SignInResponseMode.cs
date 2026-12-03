namespace Hostpanel.Sdk.Plugins.SignIn;

/// <summary>How a provider returns to the host's callback. Since 3.19.0. Values are only ever appended.</summary>
public enum SignInResponseMode
{
    /// <summary>A browser redirect with the values in the query string (GET).</summary>
    Query = 0,

    /// <summary>A cross-site form POST with the values in the body (<c>response_mode=form_post</c>).</summary>
    FormPost = 1,
}
