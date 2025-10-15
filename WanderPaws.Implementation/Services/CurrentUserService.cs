using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Services
{
    public class CurrentUserService(IHttpContextAccessor contextAccessor) : ICurrentUserService
    {
        public string Email => contextAccessor.HttpContext?.User?.Identity?.Name
        ?? throw new UnauthorizedAccessException("User not authenticated");

        public int UserId
        {
            get
            {
                var userIdClaim = contextAccessor.HttpContext?.User
                    ?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (int.TryParse(userIdClaim, out var id))
                    return id;

                throw new UnauthorizedAccessException("User not authenticated");
            }
        }
        public bool IsAuthenticated => contextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    }
}
