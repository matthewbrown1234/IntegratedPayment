namespace IntegratedPayment.Core.PaymentProviderIntegration;

public interface IPaymentProcessorConfiguration
{
    string ApiUrl { get; }
    string WorkstationId { get; }
    string ClientEnvironment { get; }
}
