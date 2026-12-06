using System.ComponentModel.DataAnnotations;
using Core.Enums.Payment;
using Core.Enums.Payment.Moc;

namespace Application.DTO.External.PaymentMoc;

public class PaymentMocProcessData
{
    [EmailAddress]
    public string Email { get; set; } = default!;

    [Range(1, int.MaxValue)]
    public int PaymentId { get; set; }

    [Range(0, double.MaxValue)]
    public double Value { get; set; }

    [EnumDataType(typeof(PaymentMocStatusEnum))]
    public int Status { get; set; }
}