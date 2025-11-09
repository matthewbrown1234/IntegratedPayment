using System.Text.Json.Serialization;

namespace IntegratedPayment.Core.EventModels;

[JsonSerializable(typeof(PaymentProcessorEvent))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
public partial class PaymentProcessorEventJsonSerializerContext : JsonSerializerContext
{
}

public record PaymentProcessorEvent : IBaseEvent<string>
{
    public Guid WorkflowId { get; set; }
    public PaymentEventType PaymentEventType { get; set; }
    public string Body { get; set; }
}
