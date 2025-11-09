using IntegratedPayment.Core.Services.Http;

namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentRepliedTimeoutEventValidator
{
    public static bool Validate(HttpResult httpResult)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentRepliedTimeoutEvent(
    Guid WorkflowId,
    HttpResult Body
) : IBaseEvent<HttpResult>
{
    public PaymentEventType PaymentEventType =>
        PaymentEventType.PaymentProviderAuthPaymentRepliedTimeout;
}
