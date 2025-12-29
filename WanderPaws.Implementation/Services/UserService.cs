using Microsoft.EntityFrameworkCore;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;
using WanderPaws.DataAccess;

namespace WanderPaws.Implementation.Services
{
    public class UserService(WanderPawsContext db, IPasswordHasherService passwordService) : IUserService
    {
        public async Task<bool> UserExistsAsync(string email, CancellationToken ct)
        {
            return await db.Users.AnyAsync(x => x.Email == email, ct);
        }

        public async Task<bool> IsValidUserCredentialsAsync(string email, string password, CancellationToken ct)
        {
            return await db.Users.AnyAsync(x => x.Email == email && x.Password == password, ct);
        }

        public async Task<UserLoginDto> GetUserLoggingDetailsByEmailAsync(string email, CancellationToken ct)
        {
            var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, ct) ?? throw new Exception("User does not exist");

            return new UserLoginDto
            {
                Id = user.Id,
                Email = user.Email,
                Password = user.Password
            };
        }

        public async Task<UserDto> GetUserByEmailAsync(string email, CancellationToken ct)
        {
            var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email, ct) ?? throw new Exception("User does not exist");

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Municipality = user.Municipality,
                ZipCode = user.ZipCode
            };
        }

        public async Task<UserDto> GetUserByIdAsync(int id, CancellationToken ct)
        {
            var user = await db.Users.SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw new Exception("User does not exist");

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Municipality = user.Municipality,
                ZipCode = user.ZipCode
            };
        }

        public async Task RegisterUserAsync(RegisterUserDto user, CancellationToken ct)
        {
            user.Password = passwordService.HashPassword(user.Password);

            db.Users.Add(new Domain.Entities.User
            {
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Password = user.Password
            });

            await db.SaveChangesAsync(ct);
        }

        public async Task<UserDto> UpdateUserAsync(UserDto user, CancellationToken ct)
        {
            var userToUpdate = await db.Users.SingleOrDefaultAsync(u => u.Id == user.Id, ct);

            userToUpdate.FullName = user.FullName;
            userToUpdate.PhoneNumber = user.PhoneNumber;
            userToUpdate.Address = user.Address;
            userToUpdate.Municipality = user.Municipality;
            userToUpdate.ZipCode = user.ZipCode;

            await db.SaveChangesAsync(ct);

            return new UserDto
            {
                Id = userToUpdate.Id,
                Email = userToUpdate.Email,
                FullName = userToUpdate.FullName,
                PhoneNumber = userToUpdate.PhoneNumber,
                Address = userToUpdate.Address,
                Municipality = userToUpdate.Municipality,
                ZipCode = userToUpdate.ZipCode
            };
        }

        public async Task DeactivateUserAsync(int userId, CancellationToken ct)
        {
            var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId, ct) ?? throw new Exception("User not found");

            user.IsActive = false;

            await db.SaveChangesAsync(ct);
        }
    }
}
