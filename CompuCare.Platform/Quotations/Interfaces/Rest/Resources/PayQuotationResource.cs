namespace CompuCare.Platform.Quotations.Interfaces.Rest.Resources;

/// <summary>
///     Stripe PaymentMethod id (pm_...) created by Stripe.js in the browser (test mode) and the payer email.
/// </summary>
public record PayQuotationResource(string Token, string Email);
