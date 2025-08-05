using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Models;

public class SalesWithItemViewVm
{
    public Sale Sale { get; set; }
    public List<StockMovementDto> StockMovements { get; set; }
}