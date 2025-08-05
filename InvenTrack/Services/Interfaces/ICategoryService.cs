using InvenTrack.Dto;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category> GetByIdAsync(Guid id);
    Task<Category> AddAsync(CategoryDto dto);
    Task<Category> UpdateAsync(CategoryDto dto);
    Task<List<SelectListItem>> GetCategorySelectListAsync();
    Task<bool> DeleteAsync(Guid id);
}