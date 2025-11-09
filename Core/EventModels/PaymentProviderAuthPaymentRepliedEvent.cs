using IntegratedPayment.Core.Services.Http;

namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentRepliedEventValidator
{
    public static bool Validate(HttpResult httpResult)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentRepliedEvent(
    Guid WorkflowId,
    HttpResult Body
) : IBaseEvent<HttpResult>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentReplied;
}
