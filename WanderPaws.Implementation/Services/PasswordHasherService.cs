using Microsoft.AspNetCore.Identity;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Services
{
    public class PasswordHasherService : IPasswordHasherService
    {
        private readonly PasswordHasher<UserDto> _passwordHasher;

        public PasswordHasherService()
        {
            _passwordHasher = new PasswordHasher<UserDto>();
        }

        public string HashPassword(string password)
        {
            // Kreira hash lozinke za korisnika
            var user = new UserDto();  // Dummy user, we don't need to actually use a specific user here.
            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            // Proverava da li se unesena lozinka poklapa sa hashiranom lozinkom
            var user = new UserDto();  // Dummy user, just for verification purpose.
            var result = _passwordHasher.VerifyHashedPassword(user, hashedPassword, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
