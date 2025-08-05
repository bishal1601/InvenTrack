using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NToastNotify;

namespace InvenTrack.Services;

public class CategoryService:ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IToastNotification _toastNotification;

    public CategoryService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IToastNotification toastNotification)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _toastNotification = toastNotification;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories.Where(u => !u.IsDeleted).ToListAsync();

    }

    public async Task<Category> GetByIdAsync(Guid id)
    {
        return await _context.Categories.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

    }

    public async Task<Category> AddAsync(CategoryDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var category = new Category()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            CreatedBy = userId
            
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<Category> UpdateAsync(CategoryDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var category = await _context.Categories.FirstOrDefaultAsync(u => u.Id == dto.Id && !u.IsDeleted);
        if (category == null)
            throw new KeyNotFoundException("Unit not found.");

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.UpdatedBy = userId;
        category.UpdatedAt= DateTime.UtcNow;
        category.IsActive= dto.IsActive;

        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<List<SelectListItem>> GetCategorySelectListAsync()
    {
        return await _context.Categories
            .Where(c => !c.IsDeleted && c.IsActive)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();
    }

    
    public async Task<bool> DeleteAsync(Guid id)
    {
        
        var IsUsed = await _context.Products.AnyAsync(p => p.CategoryId == id && !p.IsDeleted);
        if (IsUsed)
        {
            throw new InvalidOperationException("Category cannot be deleted because it is used by one or more products.");
            
        }
        
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var category = await _context.Categories.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        if (category == null)
            return false;

        category.IsDeleted = true;
        category.DeletedBy = userId;
        category.DeletedAt = DateTime.UtcNow;

        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
        return true;
    }
}