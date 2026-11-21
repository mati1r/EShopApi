using Application.DTO.External.PaymentMoc;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers.External;

public class PaymentMocController : PaymentController
{
    [HttpPost]
    [Route("Process")]
    public async Task Process([FromBody] PaymentMocProcessData request)
    {
        await Task.CompletedTask;
        //** To do add final status change and proceed from specific payment to general
    }
}
