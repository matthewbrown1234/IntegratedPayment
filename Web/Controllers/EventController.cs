using Microsoft.AspNetCore.Mvc;
using IntegratedPayment.Core.EventModels;
using IntegratedPayment.Core.JetStream;

namespace IntegratedPayment.Web.Controllers;

[ApiController]
[Route("payment/v1/[controller]")]
[CustomExceptionFilter]
public class EventController : ControllerBase
{
    private readonly ILogger<EventController> _logger;
    private readonly IJetStreamPublishService _jetStreamPublishService;

    public EventController(
        ILogger<EventController> logger,
        IJetStreamPublishService jetStreamPublishService
    )
    {
        _jetStreamPublishService = jetStreamPublishService;
        _logger = logger;
    }

    [HttpPost(template: "PaymentProviderAuthPaymentRequested")]
    public async Task<Guid> PaymentProviderAuthPaymentRequested(PaymentProviderAuthPaymentRequestedEventBody body)
    {
        var workflowId = Guid.NewGuid();
        await _jetStreamPublishService
            .ValidateBeforePublishToPaymentSubjectAsync(
                PaymentProviderAuthPaymentRequestedEventValidator.Validate,
                new PaymentProviderAuthPaymentRequestedEvent(workflowId, body)
            );
        return workflowId;
    }
}
