namespace InvenTrack.Models;

public class StockReportVm
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string UnitName { get; set; }
    public decimal TotalIn { get; set; }
    public decimal TotalOut { get; set; }
    public decimal Balance { get; set; }
    public decimal CostPrice { get; set; }

    public decimal Valuation => CostPrice * Balance;
    public string CategoryName { get; set; }
}