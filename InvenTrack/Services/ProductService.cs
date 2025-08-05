using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NToastNotify;

namespace InvenTrack.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IToastNotification _toastNotification;
    

    public ProductService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IToastNotification toastNotification)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _toastNotification = toastNotification;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        return await _context.Products
            .Where(p =>!p.IsDeleted)
            .Include(p => p.Category)
            .Include(p => p.Unit)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Unit)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
    }

    public async Task<Product?> AddAsync(ProductDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        var productExists = await _context.Products
            .AnyAsync(p => p.Code == dto.Code && !p.IsDeleted);
        if (productExists == true )
        {
            _toastNotification.AddErrorToastMessage("A product with the same code already exists.");
            throw new InvalidOperationException("A product with the same code already exists.");
        }
        var product = new Product()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            UnitId = dto.UnitId,
            CostPrice = dto.CostPrice,
            Code = dto.Code,
            CreatedBy = userId
            
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(ProductDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.Id && !p.IsDeleted);
        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.CategoryId = dto.CategoryId;
        product.UnitId = dto.UnitId;
        product.IsActive = dto.IsActive;
        product.UpdatedBy = userId;
        product.CostPrice = dto.CostPrice;

        product.UpdatedAt = DateTime.UtcNow;

        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        // var IsUsed = await _context.Products.AnyAsync(p => p.UnitId == id && !p.IsDeleted);
        // if (IsUsed)
        // {
        //     throw new InvalidOperationException("Unit cannot be deleted because it is used by one or more products.");
        //     return false;
        // }
        
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var product = await _context.Products.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        if (product == null)
            return false;

        product.IsDeleted = true;
        product.DeletedBy = userId;
        product.DeletedAt = DateTime.UtcNow;

        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return true;
    
    }

    public async Task<List<SelectListItem>> GetProductSelectListAsync()
    {
        return await _context.Products
            .Where(p => !p.IsDeleted && p.IsActive)
            .Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Name
            })
            .ToListAsync();
    }
}