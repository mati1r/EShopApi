namespace Core.Models.EShop;

public class PaymentOperation(int status, double value, int historyId, string? externalOperationId = null, int id = default)
{
    public int Id { get; private set; } = id;
    public string? ExternalOperationId { get; private set; } = externalOperationId;
    public int Status { get; private set; } = status;
    public double Value { get; private set; } = value;
    public int HistoryId { get; private set; } = historyId;
}
