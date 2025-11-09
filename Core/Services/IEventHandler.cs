using IntegratedPayment.Core.EventModels;

namespace IntegratedPayment.Core.Services;

public interface IEventHandler
{
    public Task Handle(PaymentProcessorEvent rawEvent);
}
