namespace CompuCare.Platform.Iam.Interfaces.Rest.Resources;

public record SignUpCompanyDataResource(string Name, string Ruc);

public record SignUpAdminResource(string Name, string Email, string Password);

/// <summary>
///     Stripe PaymentMethod id (pm_...) created by Stripe.js in the browser (test mode). The admin email is the payer email.
/// </summary>
public record SignUpPaymentResource(string Token);

public record SignUpResource(
    SignUpCompanyDataResource Company,
    SignUpAdminResource Admin,
    int? PlanId,
    SignUpPaymentResource? Payment);
