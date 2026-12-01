using CompuCare.Platform.Quotations.Interfaces.Acl;

namespace CompuCare.Platform.Quotations.Application.Internal.OutboundServices;

/// <summary>
///     A card charge sent to the payment gateway.
/// </summary>
/// <param name="Amount">Amount in soles (PEN). The gateway converts it to céntimos.</param>
/// <param name="Email">Payer email required by the gateway.</param>
/// <param name="SourceToken">Card token created by the gateway checkout in the browser.</param>
/// <param name="Description">Short description shown in the gateway panel.</param>
/// <param name="Metadata">Internal references (quotation, plan, company).</param>
public record PaymentChargeRequest(
    decimal Amount,
    string Email,
    string SourceToken,
    string Description,
    IReadOnlyDictionary<string, string> Metadata);

/// <summary>
///     Outbound port to the payment gateway. CompuCare only runs it in sandbox (test) mode.
/// </summary>
public interface IPaymentGateway
{
    Task<PaymentOutcome> ChargeAsync(PaymentChargeRequest request, CancellationToken cancellationToken);
}
