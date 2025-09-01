using WanderPaws.Application.DTOs;

namespace WanderPaws.Application.Interfaces
{
    public interface IUserService
    {
        Task<bool> UserExistsAsync(string email);
        Task<UserLoginDto> GetUserByEmailAsync(string email);
        Task<UserDto> GetUserByIdAsync(int id);
        Task<bool> IsValidUserCredentialsAsync(string email, string password);
        Task RegisterUserAsync(RegisterUserDto user);
    }
}
