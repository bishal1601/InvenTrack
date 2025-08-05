using InvenTrack.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class PurchaseEditVm
{
    
    public Guid Id { get; set; }
    public long InvoiceNumber { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateOnly TransactionDate { get; set; }
    public Guid StakeholderId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal => TotalAmount + TaxAmount - DiscountAmount;
    public string? StackHolderName { get; set; }

    
    public List<StockMovementDto> StockMovements { get; set; } = new List<StockMovementDto>();
    public List<SelectListItem>? StakeHolders { get; set; } = new List<SelectListItem>();
    public List<SelectListItem>? Products { get; set; } = new List<SelectListItem>();
    public List<SelectListItem>? Units { get; set; } = new List<SelectListItem>();
    public Dictionary<string, string>? ProductUnitMap { get; set; } = new Dictionary<string, string>();
    public List<SelectListItem[]>? ProductSelectLists { get; set; }


}