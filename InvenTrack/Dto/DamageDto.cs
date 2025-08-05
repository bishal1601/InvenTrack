namespace InvenTrack.Dto;

public class DamageDto  : BaseDto
{
    public long InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}