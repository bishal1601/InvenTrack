using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class SaleService : ISaleService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ApplicationDbContext _context;

    public SaleService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<long> GetInvoiceNumberAsync()
    {
        var lastInvoice = await _context.Sales
            .OrderByDescending(o => o.InvoiceNumber)
            .FirstOrDefaultAsync();
        long newInvoiceNumber = 1;
        if (lastInvoice != null)
        {
            newInvoiceNumber = lastInvoice.InvoiceNumber + 1;
        }

        return newInvoiceNumber; 
    }

    public async Task<Sale> AddAsync(SaleDto dto)
    {
        var userId = GetCurrentUserId();
        var sale = new Sale()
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
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        return sale;
    }

    public async Task<Sale> GetByIdAsync(Guid id)
    {
        return  await _context.Sales.Include(o => o.Stakeholder)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
    }

    public async Task<List<Sale>> GetAllAsync()
    {
        return await _context.Sales
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.InvoiceNumber).Include(o => o.Stakeholder)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userId = GetCurrentUserId();
        var sale = await _context.Sales
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        if (sale == null)
        {
            throw new KeyNotFoundException("Sales not found.");
        }
        sale.IsDeleted = true;
        sale.DeletedBy = userId;
        sale.DeletedAt = DateTime.UtcNow;
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Sale> UpdateAsync(SaleDto dto)
    {
        var userId = GetCurrentUserId();
        var sale = await _context.Sales
            .FirstOrDefaultAsync(o => o.Id == dto.Id && !o.IsDeleted);
        if (sale == null)
        {
            throw new KeyNotFoundException("Sales not found.");
        }
        
        sale.TransactionDate = dto.TransactionDate;
        sale.Description = dto.Description;
        sale.StakeholderId = dto.StakeholderId;
        sale.DiscountAmount = dto.DiscountAmount;
        sale.TaxableAmount = dto.TaxableAmount;
        sale.TaxAmount = dto.TaxAmount;
        sale.TotalAmount = dto.TotalAmount;
        sale.UpdatedBy = userId;
        sale.UpdatedAt = DateTime.UtcNow;
        
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync();
        return sale;
    }

    public async Task<Sale> ReturnSales(Guid Id)
    {
        var userId = GetCurrentUserId();
        var sales = await _context.Sales.FindAsync(Id);
        sales.UpdatedAt = DateTime.UtcNow;
        sales.Status = Status.Returned;
        sales.UpdatedBy = userId;
        _context.Sales.Update(sales);
        await _context.SaveChangesAsync();
        return sales;
    }

    public Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        return userId;
    }
}