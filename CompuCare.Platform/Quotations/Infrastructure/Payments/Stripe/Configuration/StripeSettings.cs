namespace CompuCare.Platform.Quotations.Infrastructure.Payments.Stripe.Configuration;

/// <summary>
///     Stripe test-mode settings. The secret key must be a test key (<c>sk_test_...</c>) from the Stripe
///     Dashboard. It is read from user secrets or the <c>Stripe__SecretKey</c> environment variable and must
///     never be committed.
/// </summary>
public class StripeSettings
{
    public const string TestSecretKeyPrefix = "sk_test_";

    public string SecretKey { get; set; } = string.Empty;

    public string ApiBaseUrl { get; set; } = "https://api.stripe.com/v1/";

    /// <summary>
    ///     Lowercase ISO currency code of the charges. Plans and quotations are priced in soles.
    /// </summary>
    public string Currency { get; set; } = "pen";

    public bool IsTestModeConfigured => SecretKey.StartsWith(TestSecretKeyPrefix, StringComparison.Ordinal);
}
