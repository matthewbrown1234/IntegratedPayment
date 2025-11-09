using Microsoft.Extensions.Logging;
using IntegratedPayment.Core.EventModels;
using IntegratedPayment.Core.PaymentProviderIntegration;
using IntegratedPayment.Core.PaymentProviderIntegration.AuthorizationRequest;
using IntegratedPayment.Core.JetStream;
using IntegratedPayment.Core.Services;
using IntegratedPayment.Core.Services.Http;
using IntegratedPayment.Core.Utilities;

namespace IntegratedPayment.Core.EventHandlers;

public class PaymentProviderAuthPaymentRequestedEventHandler : IEventHandler
{
    private readonly ILogger<PaymentProviderAuthPaymentRequestedEventHandler> _logger;
    private readonly IJetStreamPublishService _jetStreamPublishService;
    private readonly IHttpPostService _httpPostService;
    private readonly IPaymentProcessorConfiguration _paymentProcessorConfiguration;

    public PaymentProviderAuthPaymentRequestedEventHandler(
        ILogger<PaymentProviderAuthPaymentRequestedEventHandler> logger,
        IJetStreamPublishService jetStreamPublishService,
        IHttpPostService httpPostService,
        IPaymentProcessorConfiguration paymentProcessorConfiguration
    )
    {
        _logger = logger;
        _jetStreamPublishService = jetStreamPublishService;
        _httpPostService = httpPostService;
        _paymentProcessorConfiguration = paymentProcessorConfiguration;
    }

    public async Task Handle(
        PaymentProcessorEvent paymentProcessorEvent
    )
    {
        var authPaymentRequestedEventBody =
            JsonSerializerUtility.DeserializeEventBody<PaymentProviderAuthPaymentRequestedEventBody>(
                paymentProcessorEvent.Body
            )!;

        var paymentProviderAuthRequestBody = PaymentProviderCreditCardAuthRequestBody
            .Build(
                clientEnvironment: _paymentProcessorConfiguration.ClientEnvironment,
                workstationId: _paymentProcessorConfiguration.WorkstationId,

                disableStoreAndForward: true,
                allowPartialApprovals: true,
                floorLimit: 0,

                requestGuid: paymentProcessorEvent.WorkflowId,
                merchantReferenceCode: paymentProcessorEvent.WorkflowId,
                terminalId: authPaymentRequestedEventBody.PaymentProviderTerminalId,
                paymentProviderStoreId: authPaymentRequestedEventBody.PaymentProviderStoreId,
                laneId: authPaymentRequestedEventBody.LaneId,
                invoiceNumber: authPaymentRequestedEventBody.InvoiceNumber,
                chargeAmount: authPaymentRequestedEventBody.ChargeAmount,
                taxAmount: authPaymentRequestedEventBody.TaxAmount,
                items: new List<PaymentProviderItem>()
            ).ToXml();

        var httpContent = _httpPostService.CreateXmlHttpContent(
            paymentProviderAuthRequestBody
        );
        var response = await _httpPostService.MakePostRequest(
            _paymentProcessorConfiguration.ApiUrl,
            httpContent,
            authPaymentRequestedEventBody.Timeout
        );
        await _jetStreamPublishService.ValidateBeforePublishToPaymentSubjectAsync(
            PaymentProviderAuthPaymentRepliedEventValidator.Validate,
            new PaymentProviderAuthPaymentRepliedEvent(
                paymentProcessorEvent.WorkflowId,
                response
            )
        );
    }
}
