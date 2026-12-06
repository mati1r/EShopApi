using System.ComponentModel.DataAnnotations;
using Core.DTO.Anonymus.Request.Order;
using Core.Enums.Payment;

namespace Application.DTO.Anonymus.Order;

public class OrderAdd : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? AddressId { get; set; }

    [EmailAddress]
    public string Email { get; set; }
    public List<OrderAddProduct> Products { get; set; }

    [EnumDataType(typeof(PaymentMethodsEnum))]
    public PaymentMethodsEnum PaymentMethod { get; set; }
    public int? HistoryId {get; set;}
    public string? AnonymusUserAccessKey { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? Street { get; set; }

    [Range(1, 9999)]
    public int? HouseNumber { get; set; }

    [Range(1, 9999)]
    public int? ApartmentNumber { get; set; }

    [Length(4, 12)]
    public string? PostalCode { get; set; }

    [Length(1, 3)]
    public string? PhonePrefix { get; set; }

    [Length(6, 15)]
    public string? PhoneNumber { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if(AddressId == null)
        {
            if(string.IsNullOrEmpty(City) || 
                string.IsNullOrEmpty(Street) || 
                string.IsNullOrEmpty(PostalCode) ||
                string.IsNullOrEmpty(PhonePrefix) || 
                string.IsNullOrEmpty(PhoneNumber) || 
                HouseNumber == null)
            {
                yield return new ValidationResult("Address details are required when AddressId is not provided.", 
                    [nameof(City), nameof(Street), nameof(HouseNumber), nameof(ApartmentNumber), nameof(PostalCode), nameof(PhonePrefix), nameof(PhoneNumber)]
                );
            }
        }
    }
}
