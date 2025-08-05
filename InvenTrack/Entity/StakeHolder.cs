namespace InvenTrack.Entity;

public class StakeHolder : AuditableEntity
{
    public string Name { get; set; }
    public string? VatNo { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public StakeHolderType Type { get; set; }
    public bool IsActive { get; set; } = true;
    
}

public enum  StakeHolderType
{
    Supplier=1,
    Customer=2
}
