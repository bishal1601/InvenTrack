using InvenTrack.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class StockAdjustmentVm
{
    public Guid Id { get; set; }
    public long InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public List<StockMovementVm> StockMovements { get; set; } = new List<StockMovementVm>();
    public List<StockMovementDto> StockMovementDtos { get; set; } = new List<StockMovementDto>();
    public List<SelectListItem>? Products { get; set; } = new List<SelectListItem>();
    public List<SelectListItem>? Units { get; set; } = new List<SelectListItem>();
    public Dictionary<string, string>? ProductUnitMap { get; set; } = new Dictionary<string, string>();
}
