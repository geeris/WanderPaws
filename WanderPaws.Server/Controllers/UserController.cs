using MediatR;
using Microsoft.AspNetCore.Mvc;
using WanderPaws.Application.DTOs;
using WanderPaws.Implementation.User.Queries;

namespace WanderPaws.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<UserDto> GetCurrentUser([FromQuery] GetCurrentUserQuery request)
        {
            return await mediator.Send(request);
        }
    }
}
