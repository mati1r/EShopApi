using Application.DTO.External.PaymentMoc;
using Core.Enums.Payment.Moc;
using Core.IServices.Anonymus.Payment;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers.External;

public class PaymentMocController(IPaymentMocProcessService paymentMocProcessService) : PaymentController
{
    private readonly IPaymentMocProcessService _paymentMocProcessService = paymentMocProcessService;

    [HttpPost]
    [Route("Process")]
    public async Task Process([FromBody] PaymentMocProcessData request)
    {
        await _paymentMocProcessService.ProcessStatus(request.PaymentId, request.Email, request.Value, (PaymentMocStatusEnum)request.Status);
    }
}
