using IntegratedPayment.Core.EventModels;

namespace IntegratedPayment.Core.Services;

public interface IPaymentProcessorEventReducer
{
    public void Handle(PaymentProcessorEvent rawEvent);
}
