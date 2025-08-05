using InvenTrack.Dto;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class StockAdjustmentEditVm
{
    public Guid? Id { get; set; }
    public string InvoiceNumber { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    
    public string? Description { get; set; }
    
    public List<StockMovementDto> StockMovements { get; set; } = new List<StockMovementDto>();
    
    public List<SelectListItem>? Products { get; set; } = new List<SelectListItem>();
    public List<SelectListItem>? Units { get; set; } = new List<SelectListItem>();
    public Dictionary<string, string>? ProductUnitMap { get; set; } = new Dictionary<string, string>();
    public List<SelectListItem[]>? ProductSelectLists { get; set; }
}