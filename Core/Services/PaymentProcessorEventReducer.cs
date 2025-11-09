using Microsoft.Extensions.Logging;
using IntegratedPayment.Core.EventHandlers;
using IntegratedPayment.Core.EventModels;

namespace IntegratedPayment.Core.Services;

public class PaymentProcessorEventReducer : IPaymentProcessorEventReducer
{
    private readonly PaymentProviderAuthPaymentRequestedEventHandler
        _paymentProviderAuthPaymentRequestedEventHandler;

    private readonly PaymentProviderAuthPaymentRepliedEventHandler
        _paymentProviderAuthPaymentRepliedEventHandler;

    private readonly PaymentProviderAuthPaymentRepliedAnswerEventHandler
        _paymentProviderAuthPaymentRepliedAnswerEventHandler;

    private readonly PaymentProviderAuthPaymentAuthorizedEventHandler _paymentProviderAuthPaymentAuthorizedEventHandler;

    private readonly ILogger<PaymentProcessorEventReducer> _logger;

    public PaymentProcessorEventReducer(
        PaymentProviderAuthPaymentRequestedEventHandler paymentProviderAuthPaymentRequestedEventHandler,
        PaymentProviderAuthPaymentRepliedEventHandler paymentProviderAuthPaymentRepliedEventHandler,
        PaymentProviderAuthPaymentRepliedAnswerEventHandler
            paymentProviderAuthPaymentRepliedAnswerEventHandler,
        PaymentProviderAuthPaymentAuthorizedEventHandler paymentProviderAuthPaymentAuthorizedEventHandler,
        ILogger<PaymentProcessorEventReducer> logger
    )
    {
        _paymentProviderAuthPaymentRequestedEventHandler = paymentProviderAuthPaymentRequestedEventHandler;
        _paymentProviderAuthPaymentRepliedEventHandler = paymentProviderAuthPaymentRepliedEventHandler;
        _paymentProviderAuthPaymentRepliedAnswerEventHandler =
            paymentProviderAuthPaymentRepliedAnswerEventHandler;
        _paymentProviderAuthPaymentAuthorizedEventHandler = paymentProviderAuthPaymentAuthorizedEventHandler;
        _logger = logger;
    }

    private async void TryHandle(
        Func<PaymentProcessorEvent, Task> handler,
        PaymentProcessorEvent rawEvent
    )
    {
        try
        {
            await Task.Run(async () => { await handler(rawEvent); });
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error handling event. PaymentEventType: {0}",
                rawEvent.PaymentEventType);
        }
    }

    public void Handle(PaymentProcessorEvent rawEvent)
    {
        _logger.LogDebug(
            "Handling event. PaymentEventType: {PaymentEventType}. WorkflowId: {WorkflowId} Body: {Body}",
            rawEvent.PaymentEventType, rawEvent.WorkflowId, rawEvent.Body);
        switch (rawEvent.PaymentEventType)
        {
            case PaymentEventType.PaymentProviderAuthPaymentRequested:
                TryHandle(
                    _paymentProviderAuthPaymentRequestedEventHandler.Handle,
                    rawEvent
                );
                break;
            case PaymentEventType.PaymentProviderAuthPaymentReplied:
                TryHandle(
                    _paymentProviderAuthPaymentRepliedEventHandler.Handle,
                    rawEvent
                );
                break;
            case PaymentEventType.PaymentProviderAuthPaymentRepliedAnswer:
                TryHandle(
                    _paymentProviderAuthPaymentRepliedAnswerEventHandler.Handle,
                    rawEvent
                );
                break;
            case PaymentEventType.PaymentProviderAuthPaymentAuthorized:
                TryHandle(
                    _paymentProviderAuthPaymentAuthorizedEventHandler.Handle,
                    rawEvent
                );
                break;
            case PaymentEventType.PaymentProviderAuthPaymentRepliedFailure:
            case PaymentEventType.PaymentProviderAuthPaymentRepliedTimeout:
            case PaymentEventType.PaymentProviderAuthPaymentRepliedException:
            case PaymentEventType.PaymentProviderAuthPaymentDeclined:
            case PaymentEventType.PaymentProviderAuthPaymentFailed:
                break;
            default:
                throw new ArgumentException("Invalid event type. Not Handled.");
        }
    }
}
