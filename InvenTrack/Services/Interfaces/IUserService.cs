using InvenTrack.Dto;

namespace InvenTrack.Services.Interfaces;

public interface IUserService
{
    public Task<User> CreateUserAsync(UserDto dto);
    public Task<User?> LoginUserAsync(string username, string password);

    Task<bool> IsUsernameAvailableAsync();
    Task<User> CreateDefultUser(UserDto dto);
}