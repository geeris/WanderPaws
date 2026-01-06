using MediatR;
using Microsoft.AspNetCore.Mvc;
using WanderPaws.Application.DTOs;
using WanderPaws.Implementation.PetListing.Command;
using WanderPaws.Implementation.PetListing.Query;

namespace WanderPaws.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetListingController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<List<PetListingDto>> GetPetListings(CancellationToken ct)
        {
            return await mediator.Send(new GetPetListingsQuery(), ct); // search and filter
        }

        [HttpGet("{petListingId}")]
        public async Task<PetListingDto> GetPetListingById(int petListingId, CancellationToken ct)
        {
            return await mediator.Send(new GetPetListingByIdQuery { PetListingId = petListingId }, ct);
        }

        [HttpGet("pet/{petId}")]
        public async Task<List<PetListingDto>> GetPetListingByPetId(int petId, CancellationToken ct)
        {
            return await mediator.Send(new GetPetListingsByPetIdQuery { PetId = petId }, ct);
        }

        [HttpGet("user/{userId}")]
        public async Task<List<PetListingDto>> GetPetListingsByUserId(int userId, CancellationToken ct)
        {
            return await mediator.Send(new GetPetListingsByUserIdQuery { UserId = userId }, ct);
        }

        [HttpPost("create")]
        public async Task<PetListingDto> CreatePetListing([FromBody] CreatePetListingCommand request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }

        [HttpPut("update")]
        public async Task<PetListingDto> UpdatePetListing([FromBody] UpdatePetListingCommand request, CancellationToken ct)
        {
            return await mediator.Send(request, ct);
        }

        [HttpPatch("resolve/{petListingId}")]
        public async Task<Unit> ResolvePetListing(int petListingId, CancellationToken ct)
        {
            return await mediator.Send(new ResolvePetListingCommand { PetListingId = petListingId }, ct);
        }

        [HttpPatch("close/{petListingId}")]
        public async Task<Unit> ClosePetListing(int petListingId, CancellationToken ct)
        {
            return await mediator.Send(new ClosePetListingCommand { PetListingId = petListingId }, ct);
        }

        [HttpPatch("deactivate/{petListingId}")]
        public async Task<Unit> DeactivatePetListing(int petListingId, CancellationToken ct)
        {
            return await mediator.Send(new DeactivatePetListingCommand { PetListingId = petListingId }, ct);
        }
    }
}
