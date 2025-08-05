namespace InvenTrack.Models;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public decimal TotalStockValue { get; set; }
    public decimal TotalSalesToday { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public decimal TotalPurchasesToday { get; set; }
    public int TotalVendors { get; set; }
    public int TotalUnits { get; set; }
        
    // Chart data
    public List<ChartData> MonthlySalesData { get; set; } = new();
    public List<ChartData> MonthlyPurchaseData { get; set; } = new();
    public List<ChartData> StockLevelsData { get; set; } = new();
}

