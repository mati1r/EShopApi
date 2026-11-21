using Application.DTO.Anonymus.Order;
using Core.IServices.Anonymus;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers.Anonymus;

public class OrderController(IOrderService orderService) : AnonymusController
{
    private readonly IOrderService _orderService = orderService;

    [HttpPost]
    [Route("Order")]
    public async Task Order([FromBody] OrderAdd request)
    {
        await _orderService.OrderProducts(request.Email, request.AddressId, request.Products, request.PaymentMethod, request.HistoryId, request.AnonymusUserAccessKey);
    }
}
