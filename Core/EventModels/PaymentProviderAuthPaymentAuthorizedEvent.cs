namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentAuthorizedEventValidator
{
    public static bool Validate(
        PaymentProviderAuthPaymentAuthorizedBody paymentProviderAuthPaymentAuthorizedBody)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentAuthorizedEvent(
    Guid WorkflowId,
    PaymentProviderAuthPaymentAuthorizedBody Body
) : IBaseEvent<PaymentProviderAuthPaymentAuthorizedBody>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentAuthorized;
}

public readonly record struct PaymentProviderAuthPaymentAuthorizedBody(
    decimal Amount,
    long ProcessorSeconds
);
