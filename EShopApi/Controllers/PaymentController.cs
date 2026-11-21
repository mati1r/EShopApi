using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[Route("Api/Payment/[controller]")]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "payment")]
public class PaymentController : ControllerBase
{
}