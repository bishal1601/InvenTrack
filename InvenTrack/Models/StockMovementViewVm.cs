using InvenTrack.Entity;

namespace InvenTrack.Models;

public class StockMovementViewVm
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
}