namespace CompuCare.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Card token created by Culqi Checkout in the browser (sandbox) and the payer email.
/// </summary>
public record RenewSubscriptionResource(string Token, string Email);
