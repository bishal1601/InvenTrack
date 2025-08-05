using InvenTrack.Entity;

namespace InvenTrack.Models;

public class DamageFilterView
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public List<Damage> Damage { get; set; }
}