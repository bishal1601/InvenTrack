using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;


public class OpeningService : IOpeningService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public OpeningService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<long> GetInvoiceNumberAsync()
    {
        var lastInvoice = await _context.Openings
            .OrderByDescending(o => o.InvoiceNumber)
            .FirstOrDefaultAsync();
        long newInvoiceNumber = 1;
        if (lastInvoice != null)
        {
            newInvoiceNumber = lastInvoice.InvoiceNumber + 1;
        }

        return newInvoiceNumber;
    }

    public async Task<Opening> AddAsync(OpeningDto opening)
    {
        
    var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var newOpening = new Opening()
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = await GetInvoiceNumberAsync(),
            Date = opening.Date,
            Amount = opening.Amount,
            CreatedBy = userId
        };

        _context.Openings.Add(newOpening);
        await _context.SaveChangesAsync();
        return newOpening;
    }

    public async Task<Opening> GetByIdAsync(Guid id)
    {
        return await _context.Openings
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
    }

    public async Task<List<Opening>> GetAllAsync()
    {
        return await _context.Openings
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.InvoiceNumber)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        var opening = await _context.Openings
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        if (opening == null)
        {
            throw new KeyNotFoundException("Opening stock not found.");
        }
        opening.IsDeleted = true;
        opening.DeletedAt = DateTime.UtcNow;
        opening.DeletedBy = userId;
        _context.Openings.Update(opening);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Opening> UpdateAsync(OpeningDto opening)
    {
        var userId = GetCurrentUserId();
        var existingOpening = await _context.Openings
            .FirstOrDefaultAsync(o => o.Id == opening.Id && !o.IsDeleted);
        if (existingOpening == null)
        {
            throw new KeyNotFoundException("Opening stock not found.");
        }
        existingOpening.Date = opening.Date;
        existingOpening.Amount = opening.Amount;
        existingOpening.UpdatedAt= DateTime.UtcNow;
        existingOpening.UpdatedBy = userId;
        _context.Openings.Update(existingOpening);
        await _context.SaveChangesAsync();
        return existingOpening;
    }
    public Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        return userId;
    }
}