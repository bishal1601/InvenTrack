using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class UnitService : IUnitService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UnitService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<Unit>> GetAllAsync()
    {
        return await _context.Units.Where(u => !u.IsDeleted).ToListAsync();
    }

    public async Task<Unit> GetByIdAsync(Guid id)
    {
        return await _context.Units.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
    }

    public async Task<Unit> AddAsync(UnitDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var unit = new Unit()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Symbol = dto.Symbol,
            Description = dto.Description,
            CreatedBy = userId
            
        };

        _context.Units.Add(unit);
        await _context.SaveChangesAsync();
        return unit;
    }

    public async Task<Unit> UpdateAsync(UnitDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == dto.Id && !u.IsDeleted);
        if (unit == null)
            throw new KeyNotFoundException("Unit not found.");

        unit.Name = dto.Name;
        unit.Symbol = dto.Symbol;
        unit.Description = dto.Description;
        unit.UpdatedBy = userId;
        unit.UpdatedAt= DateTime.UtcNow;
        unit.IsActive= dto.IsActive;

        _context.Units.Update(unit);
        await _context.SaveChangesAsync();
        return unit;
    }

    public async Task<List<SelectListItem>> GetUnitSelectListAsync()
    {
        return _context.Units
            .Where(u => !u.IsDeleted && u.IsActive)
            .Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = u.Symbol
            })
            .ToList();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var IsUsed = await _context.Products.AnyAsync(p => p.UnitId == id && !p.IsDeleted);
        if (IsUsed)
        {
            throw new InvalidOperationException("Unit cannot be deleted because it is used by one or more products.");
            return false;
        }
        
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        if (unit == null)
            return false;

        unit.IsDeleted = true;
        unit.DeletedBy = userId;
        unit.DeletedAt = DateTime.UtcNow;

        _context.Units.Update(unit);
        await _context.SaveChangesAsync();
        return true;
            
    }
}