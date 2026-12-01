using CompuCare.Platform.Quotations.Interfaces.Acl;

namespace CompuCare.Platform.Subscriptions.Application.Internal.OutboundServices.Acl;

/// <summary>
///     ACL service used by the Subscriptions context to charge plans through the Quotations and Payments
///     context, which owns the Stripe test-mode gateway.
/// </summary>
public class ExternalPaymentService(IQuotationsContextFacade quotationsContextFacade)
{
    public Task<PaymentOutcome> ChargePlan(int companyId, int planId, string planName, decimal amount,
        string token, string email, CancellationToken cancellationToken)
    {
        return quotationsContextFacade.ChargeCard(amount, email, token, $"CompuCare - Plan {planName}",
            new Dictionary<string, string>
            {
                ["plan_id"] = planId.ToString(),
                ["company_id"] = companyId.ToString()
            }, cancellationToken);
    }
}
