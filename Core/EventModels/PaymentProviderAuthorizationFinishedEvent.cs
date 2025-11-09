namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthorizationFinishedEventValidator
{
    public static bool Validate(
        PaymentProviderAuthorizationFinishedEventBody paymentProviderAuthorizationFinishedEventBody)
    {
        return true;
    }
}

public readonly record struct PaymentProviderAuthorizationFinishedEvent(
    Guid WorkflowId,
    PaymentProviderAuthorizationFinishedEventBody Body
) : IBaseEvent<PaymentProviderAuthorizationFinishedEventBody>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentAuthorized;
}

public readonly record struct PaymentProviderAuthorizationFinishedEventBody(
    decimal Amount,
    long ProcessorSeconds
);
