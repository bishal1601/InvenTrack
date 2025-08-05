using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class StakeHolderService : IStakeHolderService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StakeHolderService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<StakeHolder>> GetAllAsync()
    {
        return await _context.StakeHolders
            .Where(s => !s.IsDeleted)
            .ToListAsync();
    }

    public async Task<StakeHolder?> GetByIdAsync(Guid id)
    {
        return await _context.StakeHolders
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
    }
    

    public async Task<StakeHolder?> AddAsync(StakeHolderDto stakeHolder)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        if (stakeHolder.VatNo != null)
        {
            var existingStakeHolder = await _context.StakeHolders
                .AnyAsync(s => s.VatNo == stakeHolder.VatNo && !s.IsDeleted);
            if (existingStakeHolder)
            {
                throw new InvalidOperationException("A stakeholder with the same VAT number already exists.");
            }
        }

        var newStakeHolder = new StakeHolder()
        {
            Id = Guid.NewGuid(),
            Name = stakeHolder.Name,
            VatNo = stakeHolder.VatNo,
            Email = stakeHolder.Email,
            PhoneNumber = stakeHolder.PhoneNumber,
            Address = stakeHolder.Address,
            CreatedBy = userId,
            Type = stakeHolder.Type
        };
        _context.StakeHolders.Add(newStakeHolder);
        await _context.SaveChangesAsync();
        return newStakeHolder;

    }
    
    public async Task<StakeHolder> UpdateAsync(StakeHolderDto stakeHolder)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        
        var isused = await _context.StakeHolders
            .AnyAsync(s => s.VatNo == stakeHolder.VatNo && s.Id != stakeHolder.Id && !s.IsDeleted);
        if (isused)
        {
            throw new InvalidOperationException("A stakeholder with the same VAT number already exists.");
        }
        var existingStakeHolder = await _context.StakeHolders
            .FirstOrDefaultAsync(s => s.Id == stakeHolder.Id && !s.IsDeleted);
        if (existingStakeHolder == null)
        {
            throw new NullReferenceException("Stakeholder not found.");
        }
        existingStakeHolder.Name = stakeHolder.Name;
        existingStakeHolder.VatNo = stakeHolder.VatNo;
        existingStakeHolder.Email = stakeHolder.Email;
        existingStakeHolder.PhoneNumber = stakeHolder.PhoneNumber;
        existingStakeHolder.Address = stakeHolder.Address;
        existingStakeHolder.Type = stakeHolder.Type;
        existingStakeHolder.UpdatedBy = userId;
        existingStakeHolder.UpdatedAt = DateTime.UtcNow;
        existingStakeHolder.IsActive = stakeHolder.IsActive;
        _context.StakeHolders.Update(existingStakeHolder);
        await _context.SaveChangesAsync();
        return existingStakeHolder;
    }

    public async Task<List<SelectListItem>> GetStakeholderSelectListAsync()
    {
        return await _context.StakeHolders
            .Where(s => !s.IsDeleted && s.IsActive)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            })
            .ToListAsync();
    }
}