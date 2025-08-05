using InvenTrack.Entity;

namespace InvenTrack.Models;

public class StockAdjustmentFilterView
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public List<StockAdjustment> StockAdjustment { get; set; }
}