namespace InvenTrack.Dto;

public class RoleDto : BaseDto
{
        public string Name { get; set; }        // e.g., "Admin", "Cashier"
        public string? Description { get; set; } // Optional: e.g., "Has full system access"
        public bool IsActive { get; set; } = true;
}