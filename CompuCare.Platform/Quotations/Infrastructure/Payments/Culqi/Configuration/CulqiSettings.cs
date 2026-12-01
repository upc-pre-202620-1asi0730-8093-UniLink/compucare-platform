namespace CompuCare.Platform.Quotations.Infrastructure.Payments.Culqi.Configuration;

/// <summary>
///     Culqi sandbox settings. The secret key must be a test key (<c>sk_test_...</c>) from the Culqi
///     integration panel. It is read from user secrets or the <c>Culqi__SecretKey</c> environment variable
///     and must never be committed.
/// </summary>
public class CulqiSettings
{
    public const string SandboxSecretKeyPrefix = "sk_test_";

    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    ///     Culqi API base address. The same address serves test and live keys; the key decides the mode.
    /// </summary>
    public string ApiBaseUrl { get; set; } = "https://api.culqi.com/v2/";

    public string CurrencyCode { get; set; } = "PEN";

    public bool IsSandboxConfigured =>
        SecretKey.StartsWith(SandboxSecretKeyPrefix, StringComparison.Ordinal);
}
