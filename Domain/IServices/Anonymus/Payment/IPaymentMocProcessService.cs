using Core.Enums.Payment.Moc;

namespace Core.IServices.Anonymus.Payment;

public interface IPaymentMocProcessService
{
    public Task ProcessStatus(int paymentId, string email, double value, PaymentMocStatusEnum status);
}
