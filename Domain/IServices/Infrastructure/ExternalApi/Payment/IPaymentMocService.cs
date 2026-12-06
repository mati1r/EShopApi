using Core.Enums.Payment.Moc;

namespace Core.IServices.Infrastructure.ExternalApi.Payment;

public interface IPaymentMocService
{
    public Task SendRequest(string email, int paymentId, double value, PaymentMocStatusEnum status);
}
