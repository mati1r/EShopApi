using System.ComponentModel.DataAnnotations;
using Core.DTO.Anonymus.Request.Order;
using Core.Enums.Payment;

namespace Application.DTO.Anonymus.Order;

public class OrderAdd
{
    [Range(1, int.MaxValue)]
    public int AddressId { get; set; }

    [EmailAddress]
    public string Email { get; set; }
    public List<OrderAddProduct> Products { get; set; }

    [EnumDataType(typeof(PaymentMethodsEnum))]
    public PaymentMethodsEnum PaymentMethod { get; set; }
    public int? HistoryId {get; set;}
    public string? AnonymusUserAccessKey { get; set; }
}
