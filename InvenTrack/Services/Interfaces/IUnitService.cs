using InvenTrack.Dto;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Services.Interfaces;

public interface IUnitService
{
    Task<List<Unit>> GetAllAsync();
    Task<Unit> GetByIdAsync(Guid id);
    Task<Unit> AddAsync(UnitDto dto);
    Task<Unit> UpdateAsync(UnitDto dto);
    Task<List<SelectListItem>> GetUnitSelectListAsync();
    Task<bool> DeleteAsync(Guid id);

}