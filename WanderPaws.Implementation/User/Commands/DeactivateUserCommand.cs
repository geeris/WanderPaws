using MediatR;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.User.Commands
{
    public class DeactivateUserCommand : IRequest<Unit>
    {
    }

    public class DeactivateUserCommandHandler(IUserService userService, ICurrentUserService currentUserService) : IRequestHandler<DeactivateUserCommand, Unit>
    {
        public async Task<Unit> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userService.GetUserByEmailAsync(currentUserService.Email, cancellationToken);
            await userService.DeactivateUserAsync(user.Id, cancellationToken);

            return Unit.Value;
        }
    }
}
