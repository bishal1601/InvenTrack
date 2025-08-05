namespace InvenTrack.Models;

public class DashboardVm
{
    public int TotalProducts { get; set; }
    public int TotalVendors { get; set; }
    public int TotalUnits { get; set; }
    public Decimal TotalSalesToday { get; set; }
    public long LowStockProducts { get; set; }
    public long OutOfStockProducts { get; set; }
    public decimal TotalStockValue { get; set; }
    public decimal TotalPurchasesToday { get; set; }
    public List<ChartData> MonthlySalesData { get; set; } = new();
    public List<ChartData> MonthlyPurchaseData { get; set; } = new();
    public List<ChartData> StockLevelsData { get; set; } = new();
}
public class ChartData
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string Color { get; set; } = string.Empty;
}