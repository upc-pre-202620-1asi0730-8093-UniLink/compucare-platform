namespace CompuCare.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Stripe PaymentMethod id (pm_...) created by Stripe.js in the browser (test mode) and the payer email.
/// </summary>
public record RenewSubscriptionResource(string Token, string Email);
