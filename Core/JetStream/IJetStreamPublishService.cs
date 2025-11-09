using IntegratedPayment.Core.EventModels;

namespace IntegratedPayment.Core.JetStream;

public interface IJetStreamPublishService
{
    public Task ValidateBeforePublishToPaymentSubjectAsync<T>(Func<T, bool> validate, IBaseEvent<T> rawEvent);
    public Task ValidateBeforePublishToPosSubjectAsync<T>(Func<T, bool> validate, IBaseEvent<T> rawEvent);
}
