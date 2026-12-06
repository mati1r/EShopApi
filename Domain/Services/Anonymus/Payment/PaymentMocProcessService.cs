using Core.Enums.Payment;
using Core.Enums.Payment.Moc;
using Core.Exceptions;
using Core.IServices.Anonymus.Payment;
using Core.Models.EShop;
using Core.Specifications.Core;
using Microsoft.Extensions.Logging;

namespace Core.Services.Anonymus.Payment;
//** This service is used to process payment status changes from the external system, its here just to showcase the idea of specific implementation.
// How it is structured will depend on accual implementation, here it is in the simplest form that just translates statuses to internal ones and makes sure that successful operation will not be overrided.
// Its a naive example that maybe some day will be expaneded on, cause to function correctly it would need some sort of queue (or locking operation on record) that would take actions
// for each paymentId in correct order, cause in this implementation it is possible to overcome status check if both action go in race condition **/
public class PaymentMocProcessService(IPaymentCommonService paymentCommonService, IRepository<PaymentOperation> paymentOperationRepository, ILogger<PaymentMocProcessService> logger) : IPaymentMocProcessService
{
    private readonly IPaymentCommonService _paymentCommonService = paymentCommonService;
    private readonly IRepository<PaymentOperation> _paymentOperationRepository = paymentOperationRepository;
    private readonly ILogger<PaymentMocProcessService> _logger = logger;

    public async Task ProcessStatus(int paymentId, string email, double value, PaymentMocStatusEnum status)
    {
        var payment = await _paymentOperationRepository.FirstOrDefaultAsync(new UniversalSpecification<PaymentOperation>(po => po.Id == paymentId))
            ?? throw new BadRequestException($"Payment operation with id {paymentId} not found");

        if (payment.Status == (int)PaymentStatusEnum.Success)
        {
            _logger.Log(LogLevel.Information, "Payment operation with id {PaymentId} was already in final status, change cannot happen",paymentId);
            return;
        }

        switch(status)
        {
            case PaymentMocStatusEnum.New:
                _logger.Log(LogLevel.Information, "Payment operation with id {PaymentId} received status {Status}, no action taken", paymentId, status);
                return;
            case PaymentMocStatusEnum.Pending:
                await _paymentCommonService.ChangeStatus(paymentId, PaymentStatusEnum.Pending, payment);
                return;
            case PaymentMocStatusEnum.TimedOut:
                await _paymentCommonService.ChangeStatus(paymentId, PaymentStatusEnum.Failed, payment);
                break;
            case PaymentMocStatusEnum.Failed:
                await _paymentCommonService.ChangeStatus(paymentId, PaymentStatusEnum.Failed, payment);
                break;
            case PaymentMocStatusEnum.Success:
                await _paymentCommonService.ChangeStatus(paymentId, PaymentStatusEnum.Success, payment);
                break;
            default:
                _logger.Log(LogLevel.Warning, "Payment operation with id {PaymentId} received unknown status {Status}", paymentId, status);
                throw new BadRequestException($"Unknown status {status}");
        }
    }
}
