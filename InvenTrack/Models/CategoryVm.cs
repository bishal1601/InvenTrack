namespace InvenTrack.Models;

public class CategoryVm
{
    public  string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}