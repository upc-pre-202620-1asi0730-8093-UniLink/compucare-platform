namespace CompuCare.Platform.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Starts a new billing period of the current plan of a company, paying it with a Stripe test PaymentMethod.
/// </summary>
public record RenewSubscriptionCommand(int CompanyId, string PaymentToken, string PayerEmail);
