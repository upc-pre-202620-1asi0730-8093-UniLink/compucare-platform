namespace CompuCare.Platform.Quotations.Domain.Model.Commands;

/// <summary>
///     A company administrator pays an approved quotation with a Stripe test PaymentMethod.
/// </summary>
public record PayQuotationCommand(int QuotationId, int CompanyId, string Token, string Email);
