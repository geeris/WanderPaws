using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WanderPaws.Application.DTOs;
using WanderPaws.Implementation.Pet.Commands;
using WanderPaws.Implementation.Pet.Queries;

namespace WanderPaws.Server.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class PetController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{petId}")]
        public async Task<PetDto> GetPetById(int petId, CancellationToken ct)
        {
            return await mediator.Send(new GetPetByIdQuery { PetId = petId }, ct);
        }

        [HttpGet("qr/{petQrCodeId}")]
        public async Task<PetDto> GetPetByQrCode(string petQrCodeId, CancellationToken ct)
        {
            return await mediator.Send(new GetPetByQrCodeQuery { PetQrCodeId = petQrCodeId }, ct);
        }

        [HttpGet("owner/{ownerId}/pets")]
        public async Task<List<PetDto>> GetPetByOwnerId(int ownerId, CancellationToken ct)
        {
            return await mediator.Send(new GetPetsByOwnerQuery { OwnerId = ownerId }, ct);
        }

        [HttpPost("create")]
        public async Task<PetDto> CreatePet([FromBody] CreatePetCommand request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }

        [HttpPut("update")]
        public async Task<PetDto> UpdatePet([FromBody] UpdatePetCommand request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }

        [HttpPatch("deactivate/{petId}")]
        public async Task<Unit> DeactivatePet(int petId, CancellationToken ct)
        {
            return await mediator.Send(new DeactivatePetCommand { PetId = petId }, ct);
        }
    }
}
