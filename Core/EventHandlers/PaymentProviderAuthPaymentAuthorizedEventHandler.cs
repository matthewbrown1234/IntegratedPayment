using Microsoft.Extensions.Logging;
using IntegratedPayment.Core.EventModels;
using IntegratedPayment.Core.JetStream;
using IntegratedPayment.Core.Services;
using IntegratedPayment.Core.Utilities;

namespace IntegratedPayment.Core.EventHandlers;

public class PaymentProviderAuthPaymentAuthorizedEventHandler : IEventHandler
{
    private readonly ILogger<PaymentProviderAuthPaymentAuthorizedEventHandler> _logger;
    private readonly IJetStreamPublishService _jetStreamPublishService;

    public PaymentProviderAuthPaymentAuthorizedEventHandler(
        ILogger<PaymentProviderAuthPaymentAuthorizedEventHandler> logger,
        IJetStreamPublishService jetStreamPublishService
    )
    {
        _logger = logger;
        _jetStreamPublishService = jetStreamPublishService;
    }

    public async Task Handle(
        PaymentProcessorEvent paymentProcessorEvent
    )
    {
        var authorizedEvent =
            JsonSerializerUtility.DeserializeEventBody<PaymentProviderAuthPaymentAuthorizedEvent>(
                paymentProcessorEvent.Body
            );
        await _jetStreamPublishService.ValidateBeforePublishToPosSubjectAsync(
            PaymentProviderAuthorizationFinishedEventValidator.Validate,
            new PaymentProviderAuthorizationFinishedEvent(
                paymentProcessorEvent.WorkflowId,
                new PaymentProviderAuthorizationFinishedEventBody(
                    authorizedEvent.Body.Amount,
                    authorizedEvent.Body.ProcessorSeconds
                )
            )
        );


        // todo call boa back.
        return;
    }
}
