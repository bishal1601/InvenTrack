using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class SalesFilterView
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public Guid? StakeholderId { get; set; }
    public List<SelectListItem> StakeHolder { get; set; } = new List<SelectListItem>();
    public List<Sale> Sales { get; set; }
    public Status Status { get; set; }
}