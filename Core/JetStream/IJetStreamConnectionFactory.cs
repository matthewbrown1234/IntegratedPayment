using NATS.Client.Core;

namespace IntegratedPayment.Core.JetStream;

public interface IJetStreamConnectionFactory
{
    public NatsConnection CreateConnection();
}
