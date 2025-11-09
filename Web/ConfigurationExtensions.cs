using IntegratedPayment.Core.EventHandlers;
using IntegratedPayment.Core.PaymentProviderIntegration;
using IntegratedPayment.Core.JetStream;
using IntegratedPayment.Core.Services;
using IntegratedPayment.Core.Services.Http;

namespace IntegratedPayment.Web;

public static class ConfigurationExtensions
{
    public static void AddApplicationConfiguration(this WebApplicationBuilder builder)
    {
        var services = builder.Services ?? throw new ArgumentNullException(nameof(builder));
        services.AddSingleton<IJetStreamConfiguration, JetStreamConfiguration>();
        services.AddSingleton<IPaymentProcessorConfiguration, PaymentProcessorConfiguration>();
        services.AddSingleton<IJetStreamConnectionFactory, JetStreamConnectionFactory>();
        services.AddSingleton<PaymentProviderAuthPaymentRequestedEventHandler>();
        services.AddSingleton<PaymentProviderAuthPaymentRepliedEventHandler>();
        services.AddSingleton<PaymentProviderAuthPaymentRepliedAnswerEventHandler>();
        services.AddSingleton<PaymentProviderAuthPaymentAuthorizedEventHandler>();
        services.AddSingleton<IPaymentProcessorEventReducer, PaymentProcessorEventReducer>();
        services.AddSingleton<IJetStreamPublishService, JetStreamPublishService>();
        services.AddSingleton<IHttpPostService, HttpPostService>();
        services.AddHostedService<JetStreamInit>();

        services.AddHostedService<PaymentEventSubscriberService>();
        services.AddHostedService<PosPaymentEventSubscriberService>();

    }
}
