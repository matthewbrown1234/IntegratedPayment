namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentDeclinedEventValidator
{
    public static bool Validate(PaymentProviderAuthPaymentDeclinedBody _)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentDeclinedEvent(
    Guid WorkflowId,
    PaymentProviderAuthPaymentDeclinedBody Body
) : IBaseEvent<PaymentProviderAuthPaymentDeclinedBody>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentDeclined;
}

public readonly record struct PaymentProviderAuthPaymentDeclinedBody(
    long ProcessorSeconds,
    string ReasonMessage
);
