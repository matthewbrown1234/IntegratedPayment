using System.Text;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using IntegratedPayment.Core.EventModels;

namespace IntegratedPayment.Core.JetStream;

public class JetStreamPublishService : IJetStreamPublishService
{
    private readonly IJetStreamConnectionFactory _jetStreamConnectionFactory;
    private readonly ILogger<JetStreamPublishService> _logger;

    public JetStreamPublishService(
        IJetStreamConnectionFactory jetStreamConnectionFactory,
        ILogger<JetStreamPublishService> logger
    )
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _jetStreamConnectionFactory = jetStreamConnectionFactory ??
                                      throw new ArgumentNullException(
                                          nameof(jetStreamConnectionFactory));
    }

    private static string BuildSubject(params string[] segments)
    {
        var subjectBuilder = new StringBuilder();
        foreach (var segment in segments)
        {
            subjectBuilder.Append($"{segment}.");
        }

        return subjectBuilder.ToString().TrimEnd('.');
    }

    private static string SerializeObject<TValue>(TValue obj)
    {
        return JsonConvert.SerializeObject(
            obj,
            new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { new StringEnumConverter() },
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            }
        );
    }

    private async Task PublishAsync(PaymentProcessorEvent jsEvent, string subject)
    {
        await using var conn = _jetStreamConnectionFactory.CreateConnection();
        var js = new NatsJSContext(conn);
        var eventSerializer = new NatsJsonContextSerializer<PaymentProcessorEvent>(PaymentProcessorEventJsonSerializerContext.Default);
        var ack = await js.PublishAsync(
            subject,
            jsEvent,
            eventSerializer
        );
        ack.EnsureSuccess();
    }


    public async Task ValidateBeforePublishToPaymentSubjectAsync<T>(Func<T, bool> validate,
        IBaseEvent<T> rawEvent)
    {
        var isValid = validate(rawEvent.Body);
        if (!isValid)
        {
            throw new ArgumentException("Validation failed.");
        }

        var jsEvent = new PaymentProcessorEvent
        {
            PaymentEventType = rawEvent.PaymentEventType,
            WorkflowId = rawEvent.WorkflowId,
            Body = SerializeObject(rawEvent.Body)
        };
        var subject = BuildSubject(
            "events",
            "payment-service",
            "payment-processor-workflow",
            jsEvent.WorkflowId.ToString()
        );
        _logger.LogInformation("Publishing to subject: {0}", subject);

        await PublishAsync(jsEvent, subject);
    }

    public async Task ValidateBeforePublishToPosSubjectAsync<T>(Func<T, bool> validate,
        IBaseEvent<T> rawEvent)
    {
        var isValid = validate(rawEvent.Body);
        if (!isValid)
        {
            throw new ArgumentException("Validation failed.");
        }

        var jsEvent = new PaymentProcessorEvent
        {
            PaymentEventType = rawEvent.PaymentEventType,
            WorkflowId = rawEvent.WorkflowId,
            Body = SerializeObject(rawEvent.Body)
        };
        var subject = BuildSubject(
            "events",
            "pos-payment",
            "payment-processor-workflow",
            jsEvent.WorkflowId.ToString()
        );

        await PublishAsync(jsEvent, subject);
    }
}
