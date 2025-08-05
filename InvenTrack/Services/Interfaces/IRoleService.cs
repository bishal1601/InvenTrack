using InvenTrack.Dto;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Repo.Interfaces;

public interface IRoleService
{
    public Task<List<SelectListItem>> GetRolesForDropdownAsync();

    Task<Role> CreateRoleAsync(RoleDto roleDto);
}