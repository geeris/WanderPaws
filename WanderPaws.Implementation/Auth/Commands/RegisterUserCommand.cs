using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Exceptions;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Auth.Commands
{
    public class RegisterUserCommand : IRequest<Unit>
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class RegisterUserCommandHandler(IUserService userService) : IRequestHandler<RegisterUserCommand, Unit>
    {
        public async Task<Unit> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var userExists = await userService.UserExistsAsync(request.Email, cancellationToken);

            if (userExists)
            {
                throw new BadRequestException("Username already exists");
            }

            var user = new RegisterUserDto
            {
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                Password = request.Password
            };

            await userService.RegisterUserAsync(user, cancellationToken);

            return Unit.Value;
        }
    }
}
