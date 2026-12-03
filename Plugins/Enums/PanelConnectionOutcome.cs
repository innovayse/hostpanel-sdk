namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>
/// How a test of the connection to a hosting panel, a virtual server platform or a registrar ended. The values start at 1
/// and 0 is not valid. A test is the one
/// operation where "cannot reach" is an answer rather than an exception, because finding that out is its purpose.
/// </summary>
public enum PanelConnectionOutcome
{
    /// <summary>The panel answered and accepted the credentials.</summary>
    Connected = 1,

    /// <summary>
    /// The server connection lacks what this panel needs other than its credentials, for example a required per-server
    /// setting, or a saved value is not usable. Nothing was sent to the panel. A plugin built before
    /// <see cref="CredentialsMissing"/> existed answers this for missing credentials as well.
    /// </summary>
    NotConfigured = 2,

    /// <summary>The panel answered and refused the credentials.</summary>
    AuthenticationFailed = 3,

    /// <summary>The panel did not answer: refused the connection, timed out, or answered something that is not the panel's API.</summary>
    Unreachable = 4,

    /// <summary>
    /// The server has no saved credential of the kind this panel signs in with (no token, key, access hash or password),
    /// so the test was not run. Nothing was sent to the panel. The host asks the operator to save the credential.
    /// </summary>
    CredentialsMissing = 5,
}
