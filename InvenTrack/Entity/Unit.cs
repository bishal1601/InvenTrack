namespace InvenTrack.Entity;

public class Unit : AuditableEntity
{
    public string Name { get; set; }
    public string Symbol { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    
}