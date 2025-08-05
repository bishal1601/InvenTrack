using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Services.Interfaces;

public interface IPurchaseService
{
    Task<long> GetInvoiceNumberAsync();
    Task<Purchase> AddAsync(PurcahseDto dto);
    Task<Purchase> GetByIdAsync(Guid id);
    Task<List<Purchase>> GetAllAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<Purchase> UpdateAsync(PurcahseDto dto);
    Task<Purchase> ReturnPurcahse(Guid id);
}