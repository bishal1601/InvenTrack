namespace InvenTrack.Dto;

public class StockAdjustmentDto
{
    public Guid Id { get; set; }
    public long InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}