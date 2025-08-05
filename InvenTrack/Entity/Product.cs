namespace InvenTrack.Entity;

public class Product : AuditableEntity
{
    public string Name { get; set; }
    public string Code { get; set; }
    public Guid CategoryId { get; set; }
    public Category Category { get; set; }
    public decimal CostPrice { get; set; }
    public Guid UnitId { get; set; }
    public Unit Unit { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}