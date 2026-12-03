using Hostpanel.Sdk.Plugins.Certificates;
using Hostpanel.Sdk.Plugins.Enums;
using Hostpanel.Sdk.Plugins.Provisioning;

namespace Hostpanel.Sdk.Tests.Fakes;

/// <summary>The contexts and values the certificate tests use. The account and the service come from <see cref="PanelFixtures"/>.</summary>
internal static class CertificateFixtures
{
    /// <summary>A CSR text; only its printed form matters to these tests.</summary>
    public const string Csr = "-----BEGIN CERTIFICATE REQUEST-----\nMIIBcsr-fixture-401\n-----END CERTIFICATE REQUEST-----";

    /// <summary>The approver address of the fixture order.</summary>
    public const string Approver = "admin@example.test";

    /// <summary>The contact e-mail of the fixture organization.</summary>
    public const string ContactEmail = "verifier@example.test";

    /// <summary>Gets the one product the scripted authority sells.</summary>
    public static CertificateProduct Product { get; } = new("dv-single", "DV Single", CertificateValidationLevel.Domain, CertificateCoverage.Single, 0, [12, 24]);

    /// <summary>Gets an organization validation order for a service that has no order yet.</summary>
    public static CertificateOrderContext Order { get; } = new(
        PanelFixtures.Server,
        new PanelService(42, null),
        "svc-42-a1",
        new PanelClientRef("client-9", "client@example.test", "A Client"),
        "dv-single",
        12,
        Csr,
        "example.test",
        ["www.example.test"],
        new CertificateDcvChoice(CertificateDcvMethod.Email, Approver),
        new CertificateOrganizationContact("Example Ltd", "1 Main Street", "Yerevan", null, "0010", "AM", "+374100000", "Ann Example", ContactEmail, "+374100001"));

    /// <summary>Gets the action context of the existing order.</summary>
    public static CertificateActionContext Action { get; } = new(PanelFixtures.Server, PanelFixtures.Service, "Cancelled");

    /// <summary>Gets an issued certificate with public material only.</summary>
    public static IssuedCertificate Issued { get; } = new(
        "-----BEGIN CERTIFICATE-----\nMIIleaf\n-----END CERTIFICATE-----",
        "-----BEGIN CERTIFICATE-----\nMIIchain\n-----END CERTIFICATE-----",
        "0A1B2C",
        new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
        new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));
}
