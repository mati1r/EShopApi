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
        await _orderService.OrderProducts(
            email: request.Email, 
            addressId: request.AddressId, 
            city: request.City,
            street: request.Street,
            houseNumber: request.HouseNumber,
            apartmentNumber: request.ApartmentNumber,
            postalCode: request.PostalCode,
            phonePrefix: request.PhonePrefix,
            phoneNumber: request.PhoneNumber,
            products: request.Products, 
            paymentType: request.PaymentMethod, 
            historyId: request.HistoryId, 
            anonymusUserAccessKey: request.AnonymusUserAccessKey
        );
    }
}
