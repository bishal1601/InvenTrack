using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class DamageService : IDamageService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DamageService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }


    public async Task<long> GetInvoiceNumberAsync()
    {
        var lastInvoice = await _context.Damages
            .OrderByDescending(o => o.InvoiceNumber)
            .FirstOrDefaultAsync();
        long newInvoiceNumber = 1;
        if (lastInvoice != null)
        {
            newInvoiceNumber = lastInvoice.InvoiceNumber + 1;
        }

        return newInvoiceNumber;    
    }

    public async Task<Damage> AddAsync(DamageDto dto)
    {
        var userId = GetCurrentUserId();
        var damage = new Damage()
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = dto.InvoiceNumber,
            Date = dto.Date,
            Amount = dto.Amount,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            Description = dto.Description,
        };
        _context.Damages.Add(damage);
        await _context.SaveChangesAsync();
        return damage;
    }

    public async Task<List<Damage>> GetAllAsync()
    {
        return await _context.Damages
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.InvoiceNumber)
            .ToListAsync();
    }

    public async Task<Damage?> GetByIdAsync(Guid id)
    {
        return  await _context.Damages
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
    }

    public async Task<Damage?> UpdateAsync(DamageDto dto)
    {
        var userId = GetCurrentUserId();
        var damage = await _context.Damages
            .FirstOrDefaultAsync(o => o.Id == dto.Id && !o.IsDeleted);
        if (damage == null)
        {
            throw new KeyNotFoundException("Stock damage not found.");
        }
        
        damage.Date = dto.Date;
        damage.Amount = dto.Amount;
        damage.Description = dto.Description;
        damage.UpdatedBy = userId;
        damage.UpdatedAt = DateTime.UtcNow;
        _context.Damages.Update(damage);
        await _context.SaveChangesAsync();
        return damage;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userId = GetCurrentUserId();
        var damage = await _context.Damages
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        if (damage == null)
        {
            throw new KeyNotFoundException("Stock damage not found.");
        }
        damage.IsDeleted = true;
        damage.DeletedBy = userId;
        damage.DeletedAt = DateTime.UtcNow;
        _context.Damages.Update(damage);
        await _context.SaveChangesAsync();
        return true;
    }

    public Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        return userId;
    }
}