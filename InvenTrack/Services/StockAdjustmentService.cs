using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class StockAdjustmentService : IStockAdjustmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StockAdjustmentService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<long> GetInvoiceNumberAsync()
    {
        var lastInvoice = await _context.StockAdjustments
            .OrderByDescending(o => o.InvoiceNumber)
            .FirstOrDefaultAsync();
        long newInvoiceNumber = 1;
        if (lastInvoice != null)
        {
            newInvoiceNumber = lastInvoice.InvoiceNumber + 1;
        }

        return newInvoiceNumber;    }

    public async Task<StockAdjustment> AddAsync(StockAdjustmentDto dto)
    {
        var userId = GetCurrentUserId();
        var stockAdjustment = new StockAdjustment
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = dto.InvoiceNumber,
            Date = dto.Date,
            Amount = dto.Amount,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            Description = dto.Description,
        };
        _context.StockAdjustments.Add(stockAdjustment);
        await _context.SaveChangesAsync();
        return stockAdjustment;
    }

    public async Task<List<StockAdjustment>> GetAllAsync()
    {
        return await _context.StockAdjustments
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.InvoiceNumber)
            .ToListAsync();
    }

    public async Task<StockAdjustment?> GetByIdAsync(Guid id)
    {
        return  await _context.StockAdjustments
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
    }

    public async Task<StockAdjustment?> UpdateAsync(StockAdjustmentDto dto)
    {
        var userId = GetCurrentUserId();
        var stockAdjustment = await _context.StockAdjustments
            .FirstOrDefaultAsync(o => o.Id == dto.Id && !o.IsDeleted);
        if (stockAdjustment == null)
        {
            throw new KeyNotFoundException("Stock adjustment not found.");
        }
        
        stockAdjustment.Date = dto.Date;
        stockAdjustment.Amount = dto.Amount;
        stockAdjustment.Description = dto.Description;
        stockAdjustment.UpdatedBy = userId;
        stockAdjustment.UpdatedAt = DateTime.UtcNow;
        _context.StockAdjustments.Update(stockAdjustment);
        await _context.SaveChangesAsync();
        return stockAdjustment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userId = GetCurrentUserId();
        var stockAdjustment = await _context.StockAdjustments
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        if (stockAdjustment == null)
        {
            throw new KeyNotFoundException("Stock adjustment not found.");
        }
        stockAdjustment.IsDeleted = true;
        stockAdjustment.DeletedBy = userId;
        stockAdjustment.DeletedAt = DateTime.UtcNow;
        _context.StockAdjustments.Update(stockAdjustment);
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