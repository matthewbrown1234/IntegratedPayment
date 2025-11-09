using Microsoft.Extensions.Logging;
using IntegratedPayment.Core.EventModels;
using IntegratedPayment.Core.PaymentProviderIntegration.PaymentProviderResponse;
using IntegratedPayment.Core.JetStream;
using IntegratedPayment.Core.Serializers;
using IntegratedPayment.Core.Services;
using IntegratedPayment.Core.Services.Http;
using IntegratedPayment.Core.Utilities;

namespace IntegratedPayment.Core.EventHandlers;

public class PaymentProviderAuthPaymentRepliedAnswerEventHandler : IEventHandler
{
    private readonly ILogger<PaymentProviderAuthPaymentRepliedAnswerEventHandler> _logger;
    private readonly IJetStreamPublishService _jetStreamPublishService;

    public PaymentProviderAuthPaymentRepliedAnswerEventHandler(
        ILogger<PaymentProviderAuthPaymentRepliedAnswerEventHandler> logger,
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
        var authPaymentRepliedSuccessEventBody =
            JsonSerializerUtility.DeserializeEventBody<HttpResult>(
                paymentProcessorEvent.Body
            )!;
        if (authPaymentRepliedSuccessEventBody.Data == null)
        {
            throw new Exception("Data is null");
        }

        var authPaymentResponse =
            CustomXmlSerializer.DeserializeXmlString<PaymentProviderResponse>(
                authPaymentRepliedSuccessEventBody.Data);

        if (authPaymentResponse == null)
        {
            throw new Exception("Data is null");
        }

        using var responseScope = _logger.BeginScope(
            new Dictionary<string, object?>() { ["authPaymentResponse"] = authPaymentResponse }
        );


        if (authPaymentResponse.Accepted())
        {
            _logger.LogDebug("Authorization accepted {0}", paymentProcessorEvent.WorkflowId);
            await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
                PaymentProviderAuthPaymentAuthorizedEventValidator.Validate,
                new PaymentProviderAuthPaymentAuthorizedEvent(
                    paymentProcessorEvent.WorkflowId,
                    new PaymentProviderAuthPaymentAuthorizedBody(
                        authPaymentResponse.ApprovedAmount!.Value,
                        authPaymentRepliedSuccessEventBody.ElapsedMilliseconds
                    )
                )
            );
            return;
        }

        if (authPaymentResponse.IsActualDecline())
        {
            var reasonMessage = "Authorization Declined" + authPaymentResponse.MessageSuffix();
            _logger.LogWarning("Authorization Declined {0}", paymentProcessorEvent.WorkflowId);
            await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
                PaymentProviderAuthPaymentDeclinedEventValidator.Validate,
                new PaymentProviderAuthPaymentDeclinedEvent(
                    paymentProcessorEvent.WorkflowId,
                    new PaymentProviderAuthPaymentDeclinedBody(
                        authPaymentRepliedSuccessEventBody.ElapsedMilliseconds,
                        reasonMessage
                    )
                )
            );
            return;
        }

        var failureReasonMessage = "Authorization failed" + authPaymentResponse.MessageSuffix();
        _logger.LogError("Authorization Failed {0}", paymentProcessorEvent.WorkflowId);
        await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
            PaymentProviderAuthPaymentFailedEventValidator.Validate,
            new PaymentProviderAuthPaymentFailedEvent(
                paymentProcessorEvent.WorkflowId,
                new PaymentProviderAuthPaymentFailedBody(
                    authPaymentRepliedSuccessEventBody.ElapsedMilliseconds,
                    failureReasonMessage
                )
            )
        );
    }
}
