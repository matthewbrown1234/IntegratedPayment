using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;

namespace IntegratedPayment.Core.JetStream;

public class JetStreamInit : BackgroundService
{
    private readonly IJetStreamConnectionFactory _jetStreamConnectionFactory;
    private readonly ILogger<JetStreamInit> _logger;

    public JetStreamInit(
        IJetStreamConnectionFactory jetStreamConnectionFactory,
        ILogger<JetStreamInit> logger
    )
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _jetStreamConnectionFactory = jetStreamConnectionFactory ??
                                      throw new ArgumentNullException(
                                          nameof(jetStreamConnectionFactory));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var conn = _jetStreamConnectionFactory.CreateConnection();
        var clusterId = "Guid.NewGuid().ToString();";
        var js = new NatsJSContext(conn);
        var paymentStream = await js.CreateStreamAsync(
            new StreamConfig(
                "payment-stream",
                new List<string>() { "events.payment-service.>" }
            )
            {
                Description = "Stream for private payments in the payment system",
                Storage = StreamConfigStorage.File,
                MaxAge = TimeSpan.FromDays(30),
                Metadata = new Dictionary<string, string>
                {
                    { "created-by", "payment-service" },
                    { "CLUSTER_ID", clusterId },
                }
            },
            stoppingToken
        );
        _logger.LogInformation("Created payment-stream");
        await paymentStream.CreateOrUpdateConsumerAsync(new ConsumerConfig
            {
                Name = "payment-service-pull-consumer",
                DurableName = "payment-service-pull-consumer",
                AckPolicy = ConsumerConfigAckPolicy.All,
                Description = "Pull consumer for payment-service",
            },
            stoppingToken);
        _logger.LogInformation("Created payment-service-pull-consumer");

        var posPaymentStream = await js.CreateStreamAsync(
            new StreamConfig(
                "pos-payment-stream",
                new List<string>() { "events.pos-payment.>" }
            )
            {
                Description = "Stream for private payments in the payment system",
                Storage = StreamConfigStorage.File,
                MaxAge = TimeSpan.FromDays(30),
                Metadata = new Dictionary<string, string>
                {
                    { "created-by", "payment-service" },
                    { "CLUSTER_ID", clusterId },
                }
            },
            stoppingToken
        );
        _logger.LogInformation("Created pos-payment-stream");
        await posPaymentStream.CreateOrUpdateConsumerAsync(new ConsumerConfig
            {
                Name = "pos-payment-pull-consumer",
                DurableName = "pos-payment-pull-consumer",
                AckPolicy = ConsumerConfigAckPolicy.All,
                Description = "Pull consumer for pos-payment",
            },
            stoppingToken);
        _logger.LogInformation("Created pos-payment-pull-consumer");
    }
}
