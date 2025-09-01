using WanderPaws.Application.DTOs;

namespace WanderPaws.Application.Interfaces
{
    public interface IUserService
    {
        Task<bool> UserExistsAsync(string email, CancellationToken ct);
        Task<bool> IsValidUserCredentialsAsync(string email, string password, CancellationToken ct);

        Task<UserLoginDto> GetUserLoggingDetailsByEmailAsync(string email, CancellationToken ct);
        Task<UserDto> GetUserByEmailAsync(string email, CancellationToken ct);
        Task<UserDto> GetUserByIdAsync(int id, CancellationToken ct);
        Task RegisterUserAsync(RegisterUserDto user, CancellationToken ct);
        Task<UserDto> UpdateUserAsync(UserDto user, CancellationToken ct);
        Task DeactivateUserAsync(int userId, CancellationToken ct);
    }
}
