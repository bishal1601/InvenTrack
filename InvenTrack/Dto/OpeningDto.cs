namespace InvenTrack.Dto;

public class OpeningDto
{
    public Guid? Id { get; set; }
    public string InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
}