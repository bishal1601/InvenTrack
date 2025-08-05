using InvenTrack.Dto;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Services.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product?> AddAsync(ProductDto dto);
    Task<Product> UpdateAsync(ProductDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<List<SelectListItem>> GetProductSelectListAsync();
}