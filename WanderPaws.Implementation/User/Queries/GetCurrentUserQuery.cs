using MediatR;
using Microsoft.AspNetCore.Http;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.User.Queries
{
    public class GetCurrentUserQuery : IRequest<UserDto>
    {
        public class GetCurrentUserQueryHandler(IUserService userService, IHttpContextAccessor contextAccessor) : IRequestHandler<GetCurrentUserQuery, UserDto>
        {
            public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
            {
                var check = contextAccessor.HttpContext.User.Identity.Name;

                var loginUser = await userService.GetUserByEmailAsync(check);

                return await userService.GetUserByIdAsync(loginUser.Id);
            }
        }
    }
}
