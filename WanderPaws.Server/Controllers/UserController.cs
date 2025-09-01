using MediatR;
using Microsoft.AspNetCore.Mvc;
using WanderPaws.Application.DTOs;
using WanderPaws.Implementation.User.Commands;
using WanderPaws.Implementation.User.Queries;

namespace WanderPaws.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<UserDto> GetCurrentUser([FromQuery] GetCurrentUserQuery request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }

        [HttpPut]
        public async Task<UserDto> UpdateUser([FromBody] UpdateUserCommand request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }

        [HttpPatch]
        public async Task<Unit> DeactivateUser([FromQuery] DeactivateUserCommand request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }
    }
}
