namespace CompuCare.Platform.Quotations.Interfaces.Rest.Resources;

/// <summary>
///     Card token created by Culqi Checkout in the browser (sandbox) and the payer email.
/// </summary>
public record PayQuotationResource(string Token, string Email);
