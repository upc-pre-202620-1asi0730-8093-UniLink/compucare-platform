namespace CompuCare.Platform.Subscriptions.Interfaces.Rest.Resources;

public record BillingResource(string Name, string Email);

/// <summary>
///     Stripe PaymentMethod id (pm_...) created by Stripe.js in the browser (test mode).
/// </summary>
public record PaymentTokenResource(string Token);

public record SubscribeResource(int PlanId, BillingResource Billing, PaymentTokenResource Payment);
