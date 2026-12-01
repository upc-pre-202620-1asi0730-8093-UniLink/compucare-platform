namespace CompuCare.Platform.Subscriptions.Interfaces.Rest.Resources;

public record BillingResource(string Name, string Email);

/// <summary>
///     Card token created by Culqi Checkout in the browser (sandbox).
/// </summary>
public record PaymentTokenResource(string Token);

public record SubscribeResource(int PlanId, BillingResource Billing, PaymentTokenResource Payment);
