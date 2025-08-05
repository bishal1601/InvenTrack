namespace InvenTrack.Entity;

public class Category : AuditableEntity
{
    public  string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}