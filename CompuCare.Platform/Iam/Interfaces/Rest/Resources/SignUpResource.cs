namespace CompuCare.Platform.Iam.Interfaces.Rest.Resources;

public record SignUpCompanyDataResource(string Name, string Ruc);

public record SignUpAdminResource(string Name, string Email, string Password);

/// <summary>
///     Card token created by Culqi Checkout in the browser (sandbox). The admin email is the payer email.
/// </summary>
public record SignUpPaymentResource(string Token);

public record SignUpResource(
    SignUpCompanyDataResource Company,
    SignUpAdminResource Admin,
    int? PlanId,
    SignUpPaymentResource? Payment);
