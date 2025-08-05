using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Models;

public class PurchaseWithItemViewVm
{
    public Purchase Purchases { get; set; }
    public List<StockMovementDto> StockMovements { get; set; }
}