using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Services.Interfaces;

public interface IOpeningService
{
    Task<long> GetInvoiceNumberAsync();
    Task<Opening> AddAsync(OpeningDto opening);
    Task<Opening> GetByIdAsync(Guid id);
    Task<List<Opening>> GetAllAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<Opening> UpdateAsync(OpeningDto opening);
    
}