using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class PurchaseFilterView
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public Guid? StakeholderId { get; set; }
    public List<SelectListItem> StakeHolder { get; set; } = new List<SelectListItem>();
    public List<Purchase> Purchase { get; set; }
    public Status Status { get; set; }
}