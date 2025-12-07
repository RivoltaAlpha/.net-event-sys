using EventManagement.Models.DTOs.User;

namespace EventManagement.Services.Interfaces;

public interface IUserService
{
    Task<UserDto> RegisterUserAsync(CreateUserDto createUserDto);
    Task<string?> LoginAsync(LoginDto loginDto);
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
    Task<bool> DeleteUserAsync(int id);
}
