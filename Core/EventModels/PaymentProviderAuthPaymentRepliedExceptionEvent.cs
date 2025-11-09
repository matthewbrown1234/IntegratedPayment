using IntegratedPayment.Core.Services.Http;

namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentRepliedExceptionEventValidator
{
    public static bool Validate(HttpResult httpResult)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentRepliedExceptionEvent(
    Guid WorkflowId,
    HttpResult Body
) : IBaseEvent<HttpResult>
{
    public PaymentEventType PaymentEventType =>
        PaymentEventType.PaymentProviderAuthPaymentRepliedException;
}
