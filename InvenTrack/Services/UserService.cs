using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class UserService : IUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ApplicationDbContext _context;

    public UserService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public async Task<User> CreateUserAsync(UserDto dto)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var hasher = new PasswordHasher<object>();
        string hashedPassword = hasher.HashPassword(null, dto.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = dto.Username,
            FullName = dto.FullName,
            Email = dto.Email,
            Password = hashedPassword,
            IsActive = dto.IsActive,
            RoleId = dto.RoleId,
            CreatedBy = userId,
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    // ✅ Login method
    public async Task<User?> LoginUserAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

        if (user == null)
            return null;

        var hasher = new PasswordHasher<object>();
        var result = hasher.VerifyHashedPassword(null, user.Password, password);

        return result == PasswordVerificationResult.Success ? user : null;
    }

    public async Task<bool> IsUsernameAvailableAsync()
    {
        var isExists = await _context.Users.ToListAsync();
        if(isExists == null || isExists.Count == 0)
        {
            return false; // No users exist, so username is available
        }
        else
        {
            return true;
        }
    }
    public async Task<User> CreateDefultUser(UserDto dto)
    {
        

        var hasher = new PasswordHasher<object>();
        string hashedPassword = hasher.HashPassword(null, dto.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = dto.Username,
            FullName = dto.FullName,
            Email = dto.Email,
            Password = hashedPassword,
            IsActive = dto.IsActive,
            RoleId = dto.RoleId,
            CreatedBy = dto.CreatedBy,
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }
}
