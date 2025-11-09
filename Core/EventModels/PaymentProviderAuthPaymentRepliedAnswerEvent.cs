using IntegratedPayment.Core.Services.Http;

namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentRepliedAnswerEventValidator
{
    public static bool Validate(HttpResult httpResult)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentRepliedAnswerEvent(
    Guid WorkflowId,
    HttpResult Body
) : IBaseEvent<HttpResult>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentRepliedAnswer;
}
