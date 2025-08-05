namespace InvenTrack.Dto;

public class CategoryDto : BaseDto
{
    public  string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}