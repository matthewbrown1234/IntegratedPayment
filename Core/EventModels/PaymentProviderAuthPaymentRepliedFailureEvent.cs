using IntegratedPayment.Core.Services.Http;

namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentRepliedFailureEventValidator
{
    public static bool Validate(HttpResult httpResult)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentRepliedFailureEvent(
    Guid WorkflowId,
    HttpResult Body
) : IBaseEvent<HttpResult>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentRepliedFailure;
}
