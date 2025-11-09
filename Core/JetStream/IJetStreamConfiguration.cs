namespace IntegratedPayment.Core.JetStream;

public interface IJetStreamConfiguration
{
    public string NatsHost { get; }
    public string NatsUser { get; }
    public string NatsPassword { get; }
}
