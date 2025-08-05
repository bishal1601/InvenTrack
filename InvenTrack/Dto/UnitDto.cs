namespace InvenTrack.Dto;

public class UnitDto  : BaseDto
{
    public string Name { get; set; }
    public string Symbol { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}