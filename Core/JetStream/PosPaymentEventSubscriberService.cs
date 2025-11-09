using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream;
using IntegratedPayment.Core.EventModels;
using IntegratedPayment.Core.Services;
using Polly;
using Polly.Retry;

namespace IntegratedPayment.Core.JetStream;

public class PosPaymentEventSubscriberService : BackgroundService
{
    private readonly ILogger<PosPaymentEventSubscriberService> _logger;
    private readonly IPaymentProcessorEventReducer _paymentProcessorEventReducer;
    private readonly IJetStreamConnectionFactory _jetStreamConnectionFactory;

    public PosPaymentEventSubscriberService(
        IPaymentProcessorEventReducer paymentProcessorEventReducer,
        ILogger<PosPaymentEventSubscriberService> logger,
        IJetStreamConnectionFactory jetStreamConnectionFactory
    )
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _jetStreamConnectionFactory = jetStreamConnectionFactory ??
                                      throw new ArgumentNullException(
                                          nameof(jetStreamConnectionFactory));
        _paymentProcessorEventReducer = paymentProcessorEventReducer ??
                                        throw new ArgumentNullException(
                                            nameof(paymentProcessorEventReducer));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var conn = _jetStreamConnectionFactory.CreateConnection();
        var js = new NatsJSContext(conn);

        var retryPolicy = new ResiliencePipelineBuilder<INatsJSConsumer>()
            .AddTimeout(TimeSpan.FromMinutes(3))
            .AddRetry(new RetryStrategyOptions<INatsJSConsumer>
            {
                MaxDelay = TimeSpan.FromMinutes(3),
                UseJitter = true,
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<INatsJSConsumer>()
                    .Handle<NatsJSApiNoResponseException>()
                    .Handle<NatsJSException>()
                    .Handle<NatsJSApiException>()
                    .HandleResult(r => false),
                MaxRetryAttempts = 20,
                OnRetry = (onRetryArgs) =>
                {
                    _logger.LogWarning(onRetryArgs.Outcome.Exception,
                        "Error consuming message. Attempt number: {0}", onRetryArgs.AttemptNumber);
                    return default;
                }
            })
            .AddTimeout(TimeSpan.FromSeconds(10))
            .Build();
        var consumer = await retryPolicy
            .ExecuteAsync(
                async ct =>
                    await js.GetConsumerAsync(
                        "pos-payment-stream",
                        "pos-payment-pull-consumer",
                        ct
                    ),
                stoppingToken
            );

        _logger.LogInformation("Subscribed to consumer pos-payment-pull-consumer");

        var eventSerializer = new NatsJsonContextSerializer<PaymentProcessorEvent>(
            PaymentProcessorEventJsonSerializerContext.Default
        );
        await foreach (var msg in consumer.ConsumeAsync(eventSerializer, null, stoppingToken))
        {
            _logger.LogInformation($"      Received {msg.Subject}");

            _logger.LogDebug(
                "Received message: {0}",
                msg.Data
            );
            _paymentProcessorEventReducer.Handle(msg.Data!);
            await msg.AckAsync(cancellationToken: stoppingToken);
        }

        _logger.LogInformation("Disconnected from Jetstream");
    }
}
