using Core.DTO.Anonymus.Internal.Payment;
using Core.Enums.Payment;
using Core.IServices.Anonymus;
using Core.IServices.Infrastructure.ExternalApi.Payment;
using Core.Models.EShop;

namespace Core.Services.Anonymus;
//** Since its a moc version we dont have any external system so externalOperationId will be nulled, in normal case external systems return they operationId**
public class PaymentService(IPaymentMocService paymentMocService, IRepository<PaymentOperation> paymentOperationRepository) : IPaymentService
{
    private readonly IPaymentMocService _paymentMocService = paymentMocService;
    private readonly IRepository<PaymentOperation> _paymentOperationRepository = paymentOperationRepository;
    public async Task<PaymentPayResults> Pay(string email, double value, int historyId, PaymentMethodsEnum paymentType)
    {
        var paymentOperaton = new PaymentOperation((int)PaymentStatusEnum.New, value, historyId);
        await _paymentOperationRepository.AddAsync(paymentOperaton);

        switch (paymentType)
        {
            case PaymentMethodsEnum.MocPayment:
                await _paymentMocService.SendRequest(email, paymentOperaton.Id, value, (int)PaymentStatusEnum.Success);
                return new PaymentPayResults();
            default:
                throw new NotImplementedException();
        }
    }
}
