using Microsoft.EntityFrameworkCore;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;
using WanderPaws.DataAccess;

namespace WanderPaws.Implementation.Services
{
    public class UserService(WanderPawsContext db, IPasswordHasherService passwordService) : IUserService
    {
        public async Task<bool> UserExistsAsync(string email) // Not in use ATM
        {
            return await db.Users.AnyAsync(x => x.Email == email); // Users must have unique email
        }

        public async Task<bool> IsValidUserCredentialsAsync(string email, string password)
        {
            return await db.Users.AnyAsync(x => x.Email == email && x.Password == password);
        }

        public async Task<UserLoginDto> GetUserByEmailAsync(string email)
        {
            var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email) ?? throw new Exception("User does not exist");

            return new UserLoginDto
            {
                Id = user.Id,
                Email = user.Email,
                Password = user.Password
            };
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await db.Users.SingleOrDefaultAsync(x => x.Id == id) ?? throw new Exception("User does not exist");

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                CreatedOn = user.CreatedAt
            };
        }

        public async Task RegisterUserAsync(RegisterUserDto user)
        {
            user.Password = passwordService.HashPassword(user.Password);

            db.Users.Add(new Domain.Entities.User
            {
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Password = user.Password
            });
            await db.SaveChangesAsync();
        }
    }
}
