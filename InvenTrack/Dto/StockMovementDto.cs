using System.ComponentModel.DataAnnotations;
using InvenTrack.Entity;

namespace InvenTrack.Dto;

public class StockMovementDto
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    [Required(ErrorMessage = "Product is required.")]
    //product id should not guid.empty
    [RegularExpression(@"^(?!00000000-0000-0000-0000-000000000000$).+", 
        ErrorMessage = "Product ID cannot be empty or all zeros.")]
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? UnitName { get; set; }
    public decimal? Total { get; set; }
    //quntity should be greater than 0
    [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    [Required(ErrorMessage = "Quantity is required.")]

    public decimal Quantity { get; set; } = 0;
    //rate should not less than 0
    [Range(0, double.MaxValue, ErrorMessage = "Rate must be zero or greater.")]
    [Required(ErrorMessage = "Rate is required.")]

    public decimal Rate { get; set; } = 0;
    public MovementType MovementType { get; set; }
    public Stock Stock { get; set; }
    public string? InvoiceNumber { get; set; }
    public Guid TypeId { get; set; }
    public decimal? VatPercentage { get; set; } = 0;
    public decimal? Amount { get; set; }
    
}    
