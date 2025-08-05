namespace InvenTrack.Entity;

public class Opening : AuditableEntity
{
    public long InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
}