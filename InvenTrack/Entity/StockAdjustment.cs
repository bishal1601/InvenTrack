namespace InvenTrack.Entity;

public class StockAdjustment : AuditableEntity
{
    public long InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}