using MediatR;
using Microsoft.AspNetCore.Http;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.User.Commands
{
    public class DeactivateUserCommand : IRequest<Unit>
    {
    }

    public class DeactivateUserCommandHandler(IUserService userService, IHttpContextAccessor contextAccessor) : IRequestHandler<DeactivateUserCommand, Unit>
    {
        public async Task<Unit> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userService.GetUserByEmailAsync(contextAccessor.HttpContext.User.Identity.Name, cancellationToken);
            await userService.DeactivateUserAsync(user.Id, cancellationToken);

            return Unit.Value;
        }
    }
}
