namespace CompuCare.Platform.Quotations.Interfaces.Acl;

/// <summary>
///     Result of a card charge processed by the Quotations and Payments context.
/// </summary>
/// <param name="Status">Whether the charge was approved, declined or could not be processed.</param>
/// <param name="ChargeId">The gateway charge id (for example <c>chr_test_...</c>) when approved.</param>
/// <param name="DeclineCode">The gateway decline code (for example <c>insufficient_funds</c>) when declined.</param>
public record PaymentOutcome(EPaymentOutcomeStatus Status, string? ChargeId, string? DeclineCode)
{
    public bool Succeeded => Status == EPaymentOutcomeStatus.Approved;
}

public enum EPaymentOutcomeStatus
{
    Approved,
    Declined,
    InvalidData,
    GatewayUnavailable
}
