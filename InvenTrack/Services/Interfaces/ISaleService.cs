using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Services.Interfaces;

public interface ISaleService
{
    Task<long> GetInvoiceNumberAsync();
    Task<Sale> AddAsync(SaleDto dto);
    Task<Sale> GetByIdAsync(Guid id);
    Task<List<Sale>> GetAllAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<Sale> UpdateAsync(SaleDto dto);
    Task<Sale> ReturnSales(Guid Id);
}