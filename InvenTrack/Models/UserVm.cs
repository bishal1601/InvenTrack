using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class UserVm
{
    public string Username { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid RoleId { get; set; }
    public List<SelectListItem>? Roles { get; set; } = new List<SelectListItem>();
}