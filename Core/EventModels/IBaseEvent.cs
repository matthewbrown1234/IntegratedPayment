using System.Text.Json.Serialization;

namespace IntegratedPayment.Core.EventModels;

public interface IBaseEvent<out T>
{
    public Guid WorkflowId { get; }
    public PaymentEventType PaymentEventType { get; }
    public T Body { get; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PaymentEventType
{
    PaymentProviderAuthPaymentRequested,
    PaymentProviderAuthPaymentReplied,
    PaymentProviderAuthPaymentRepliedAnswer,
    PaymentProviderAuthPaymentRepliedFailure,
    PaymentProviderAuthPaymentRepliedTimeout,
    PaymentProviderAuthPaymentRepliedException,
    PaymentProviderAuthPaymentAuthorized,
    PaymentProviderAuthPaymentDeclined,
    PaymentProviderAuthPaymentFailed,
}

