using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Repo;

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _context;

    public RoleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SelectListItem>> GetRolesForDropdownAsync()
    {
        return _context.Roles
            .Select(role => new SelectListItem
            {
                Value = role.Id.ToString(),
                Text = role.Name
            })
            .ToList();
    }

    public async Task<Role> CreateRoleAsync(RoleDto roleDto)
    {
        var role = new Role
        {
            Name = roleDto.Name,
            Description = roleDto.Description,
            IsActive = roleDto.IsActive,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = roleDto.CreatedBy
        };
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
        return role;
    }
}