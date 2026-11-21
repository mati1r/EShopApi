using Core.DTO.Anonymus.Request.Order;
using Core.Enums.Payment;

namespace Core.IServices.Anonymus;

public interface IOrderService
{
    public Task OrderProducts(string email, int addressId, List<OrderAddProduct> products, PaymentMethodsEnum paymentType, int? historyId = null, string? anonymusUserAccessKey = null, int? userId = null);
}
