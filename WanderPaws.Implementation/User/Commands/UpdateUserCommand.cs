using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.User.Commands
{
    public class UpdateUserCommand : IRequest<UserDto>
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class UpdateUserCommandHandler(IUserService userService) : IRequestHandler<UpdateUserCommand, UserDto>
    {
        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new UserDto
            {
                Id = request.Id,
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber
            };

            return await userService.UpdateUserAsync(user, cancellationToken);
        }
    }
}
