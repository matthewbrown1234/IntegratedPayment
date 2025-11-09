using IntegratedPayment.Core.PaymentProviderIntegration;

namespace IntegratedPayment.Web;

public class PaymentProcessorConfiguration : IPaymentProcessorConfiguration
{
    public string ApiUrl { get; }
    public string WorkstationId => "1";
    public string ClientEnvironment => "5.25";

    public PaymentProcessorConfiguration(IConfiguration config, ILogger<PaymentProcessorConfiguration> logger)
    {
        var paymentProcessorService = config.GetValue<string>("PAYMENT_PROCESSOR_SERVICE") ??
                          throw new ArgumentNullException("PAYMENT_PROCESSOR_SERVICE");
        var paymentProcessorPort = config.GetValue<string>("PAYMENT_PROCESSOR_PORT") ??
                       throw new ArgumentNullException("PAYMENT_PROCESSOR_PORT");

        ApiUrl = "http://" + paymentProcessorService + ":" + paymentProcessorPort;
    }
}
