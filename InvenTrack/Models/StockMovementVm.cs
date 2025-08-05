using InvenTrack.Entity;

namespace InvenTrack.Models;

public class StockMovementVm
{
    public DateOnly Date { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public Stock Stock { get; set; }
    public decimal Rate { get; set; }
    public decimal VatPercentage { get; set; }
}