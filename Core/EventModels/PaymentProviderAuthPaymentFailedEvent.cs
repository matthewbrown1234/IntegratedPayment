namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentFailedEventValidator
{
    public static bool Validate(PaymentProviderAuthPaymentFailedBody _)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentFailedEvent(
    Guid WorkflowId,
    PaymentProviderAuthPaymentFailedBody Body
) : IBaseEvent<PaymentProviderAuthPaymentFailedBody>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentAuthorized;
}

public readonly record struct PaymentProviderAuthPaymentFailedBody(
    long ProcessorSeconds,
    string ReasonMessage
);
