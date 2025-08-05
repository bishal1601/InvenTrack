using InvenTrack.Entity;

namespace InvenTrack.Models;

public class OpeningFilterView
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public List<Opening> Opening { get; set; }
}