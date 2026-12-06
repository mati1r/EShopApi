using Core.DTO.Anonymus.Internal.Payment;
using Core.Enums.Payment;
using Core.Models.EShop;

namespace Core.IServices.Anonymus.Payment;
//** Its a simplified version normaly you would have initialize payment where external system return some date like on payment gateways where you would get link
//so this version supports that but doesnt requier it
public interface IPaymentCommonService
{
    public Task<PaymentPayResults> Pay(string email, double value, int historyId, PaymentMethodsEnum paymentType);
    public Task ChangeStatus(int paymentId, PaymentStatusEnum status, PaymentOperation? payment);
}
