using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ApplicationDbContext _context;

    public PurchaseService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        return userId;
    }
    
    public async Task<long> GetInvoiceNumberAsync()
    {
        var lastInvoice = await _context.Purchases
            .OrderByDescending(o => o.InvoiceNumber)
            .FirstOrDefaultAsync();
        long newInvoiceNumber = 1;
        if (lastInvoice != null)
        {
            newInvoiceNumber = lastInvoice.InvoiceNumber + 1;
        }

        return newInvoiceNumber;    
    }

    public async Task<Purchase> AddAsync(PurcahseDto dto)
    {
        var userId = GetCurrentUserId();
        var purchase = new Purchase()
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = dto.InvoiceNumber,
            TransactionDate = dto.TransactionDate,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            Description = dto.Description,
            StakeholderId = dto.StakeholderId,
            DiscountAmount = dto.DiscountAmount,
            TaxableAmount = dto.TaxableAmount,
            TaxAmount = dto.TaxAmount,
            TotalAmount = dto.TotalAmount,
            Status = dto.Status
        };
        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }

    public async Task<Purchase> GetByIdAsync(Guid id)
    {
        return  await _context.Purchases.Include(o=> o.Stakeholder)
            
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
    }

    public async Task<List<Purchase>> GetAllAsync()
    {
        return await _context.Purchases
            .Where(o => !o.IsDeleted).Include(p=>p.Stakeholder)
            .OrderByDescending(o => o.InvoiceNumber)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userId = GetCurrentUserId();
        var purchase = await _context.Purchases
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        if (purchase == null)
        {
            throw new KeyNotFoundException("Purchase not found.");
        }
        purchase.IsDeleted = true;
        purchase.DeletedBy = userId;
        purchase.DeletedAt = DateTime.UtcNow;
        _context.Purchases.Update(purchase);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Purchase> UpdateAsync(PurcahseDto dto)
    {
        var userId = GetCurrentUserId();
        var purchase = await _context.Purchases
            .FirstOrDefaultAsync(o => o.Id == dto.Id && !o.IsDeleted);
        if (purchase == null)
        {
            throw new KeyNotFoundException("Purcahse not found.");
        }
        
        purchase.TransactionDate = dto.TransactionDate;
        purchase.Description = dto.Description;
        purchase.StakeholderId = dto.StakeholderId;
        purchase.DiscountAmount = dto.DiscountAmount;
        purchase.TaxableAmount = dto.TaxableAmount;
        purchase.TaxAmount = dto.TaxAmount;
        purchase.TotalAmount = dto.TotalAmount;
        purchase.UpdatedBy = userId;
        purchase.UpdatedAt = DateTime.UtcNow;
        
        _context.Purchases.Update(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }

    public async Task<Purchase> ReturnPurcahse(Guid id)
    {
        var userId = GetCurrentUserId();
        var purchase = await _context.Purchases.FindAsync(id);
        purchase.UpdatedAt = DateTime.UtcNow;
        purchase.Status = Status.Returned;
        purchase.UpdatedBy = userId;
        _context.Purchases.Update(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }
}