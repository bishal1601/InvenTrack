using InvenTrack.Entity;

namespace InvenTrack.Dto;

public class UserDto : BaseDto
{
    public string Username { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid RoleId { get; set; }
}