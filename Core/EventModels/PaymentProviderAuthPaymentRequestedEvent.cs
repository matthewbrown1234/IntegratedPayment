namespace IntegratedPayment.Core.EventModels;

public abstract class PaymentProviderAuthPaymentRequestedEventValidator
{
    private static bool AmountIsValid(PaymentProviderAuthPaymentRequestedEventBody authPaymentRequestedEventBody)
    {
        return authPaymentRequestedEventBody is { ChargeAmount: > 0, TaxAmount: >= 0 };
    }

    public static bool Validate(PaymentProviderAuthPaymentRequestedEventBody authPaymentRequestedEventBody)
    {
        var everythingIsValid =  AmountIsValid(authPaymentRequestedEventBody);

        if (!everythingIsValid)
        {
            throw new ArgumentException("Invalid Event");
        }

        return true;
    }
}

public readonly record struct PaymentProviderAuthPaymentRequestedEvent(
    Guid WorkflowId,
    PaymentProviderAuthPaymentRequestedEventBody Body
) : IBaseEvent<PaymentProviderAuthPaymentRequestedEventBody>
{
    public PaymentEventType PaymentEventType => PaymentEventType.PaymentProviderAuthPaymentRequested;
}

public class PaymentProviderAuthPaymentRequestedEventBody
{
    public double Timeout { get; set; } = (1.5 * 60 * 1000); // default to 1.5 minutes
    public decimal ChargeAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public string PaymentProviderStoreId { get; set; }

    public string PaymentProviderTerminalId { get; set; }
    public int LaneId { get; set; } //1
    public int InvoiceNumber { get; set; }
}
