namespace Core.Models.EShop;

public class PaymentOperation(int status, double value, int historyId, string? externalOperationId = null, int id = default)
{
    public int Id { get; private set; } = id;
    public string? ExternalOperationId { get; private set; } = externalOperationId;
    public int Status { get; private set; } = status;
    public double Value { get; private set; } = value;
    public int HistoryId { get; private set; } = historyId;
    public DateTime Created {  get; private set; } = DateTime.UtcNow;
    public DateTime? Updated { get; private set; } = null;

    public virtual History History { get; set; }

    public void UpdateStatus(int status)
    {
        Status  = status;
        Updated = DateTime.UtcNow;
    }
}
