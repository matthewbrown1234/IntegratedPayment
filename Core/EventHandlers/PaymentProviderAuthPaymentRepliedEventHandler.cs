using Microsoft.Extensions.Logging;
using IntegratedPayment.Core.EventModels;
using IntegratedPayment.Core.JetStream;
using IntegratedPayment.Core.Services;
using IntegratedPayment.Core.Services.Http;
using IntegratedPayment.Core.Utilities;

namespace IntegratedPayment.Core.EventHandlers;

public class PaymentProviderAuthPaymentRepliedEventHandler : IEventHandler
{
    private readonly ILogger<PaymentProviderAuthPaymentRepliedEventHandler> _logger;
    private readonly IJetStreamPublishService _jetStreamPublishService;

    public PaymentProviderAuthPaymentRepliedEventHandler(
        ILogger<PaymentProviderAuthPaymentRepliedEventHandler> logger,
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
        var authPaymentRepliedEventBody =
            JsonSerializerUtility.DeserializeEventBody<HttpResult>(
                paymentProcessorEvent.Body
            )!;

        switch (authPaymentRepliedEventBody.HttpResultKind)
        {
            case HttpResultKind.Success:
                await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
                    PaymentProviderAuthPaymentRepliedAnswerEventValidator.Validate,
                    new PaymentProviderAuthPaymentRepliedAnswerEvent(
                        paymentProcessorEvent.WorkflowId,
                        authPaymentRepliedEventBody
                    )
                );
                break;
            case HttpResultKind.Failure:
                await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
                    PaymentProviderAuthPaymentRepliedFailureEventValidator.Validate,
                    new PaymentProviderAuthPaymentRepliedFailureEvent(
                        paymentProcessorEvent.WorkflowId,
                        authPaymentRepliedEventBody
                    )
                );
                break;
            case HttpResultKind.Timeout:
                await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
                    PaymentProviderAuthPaymentRepliedTimeoutEventValidator.Validate,
                    new PaymentProviderAuthPaymentRepliedTimeoutEvent(
                        paymentProcessorEvent.WorkflowId,
                        authPaymentRepliedEventBody
                    )
                );
                break;
            case HttpResultKind.Exception:
                await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
                    PaymentProviderAuthPaymentRepliedExceptionEventValidator.Validate,
                    new PaymentProviderAuthPaymentRepliedExceptionEvent(
                        paymentProcessorEvent.WorkflowId,
                        authPaymentRepliedEventBody
                    )
                );
                break;
            default:
                throw new ArgumentOutOfRangeException();
        };
    }
}
