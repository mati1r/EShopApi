using Core.DTO.Anonymus.Internal.Payment;
using Core.Enums.Payment;
using Core.Enums.Payment.Moc;
using Core.Exceptions;
using Core.IServices.Anonymus.Payment;
using Core.IServices.Infrastructure.ExternalApi.Payment;
using Core.Models.EShop;
using Core.Specifications.Core;

namespace Core.Services.Anonymus.Payment;
//** Since its a moc version we dont have any external system so externalOperationId will be nulled, in normal case external systems return they operationId**
public class PaymentCommonService(IPaymentMocService paymentMocService, IRepository<PaymentOperation> paymentOperationRepository) : IPaymentCommonService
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
                await _paymentMocService.SendRequest(email, paymentOperaton.Id, value, PaymentMocStatusEnum.Success);
                return new PaymentPayResults();
            default:
                throw new NotImplementedException();
        }
    }

    public async Task ChangeStatus(int paymentId, PaymentStatusEnum status, PaymentOperation? payment)
    {
        payment ??= await _paymentOperationRepository.FirstOrDefaultAsync(new UniversalSpecification<PaymentOperation>(po => po.Id == paymentId)) 
            ?? throw new BadRequestException($"Payment operation with id {paymentId} not found");

        payment.UpdateStatus((int)status);

        await _paymentOperationRepository.UpdateAsync(payment);
    }
}
