using IntegratedPayment.Core.JetStream;

namespace IntegratedPayment.Web;

public class JetStreamConfiguration: IJetStreamConfiguration
{
    public string NatsHost { get; }
    public string NatsUser { get; }
    public string NatsPassword { get; }

    public JetStreamConfiguration(IConfiguration config, ILogger<JetStreamConfiguration> logger)
    {
        var natsService = config.GetValue<string>("NATS_SERVICE") ?? throw new ArgumentNullException("NATS_SERVICE");
        var natsPort = config.GetValue<string>("NATS_PORT") ?? throw new ArgumentNullException("NATS_PORT");
        NatsUser = config.GetValue<string>("NATS_USER") ?? throw new ArgumentNullException("NATS_USER");
        NatsPassword = config.GetValue<string>("NATS_PASSWORD") ?? throw new ArgumentNullException("NATS_PASSWORD");
        NatsHost = natsService + ":" + natsPort;
    }
}
