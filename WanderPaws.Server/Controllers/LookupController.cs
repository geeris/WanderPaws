using MediatR;
using Microsoft.AspNetCore.Mvc;
using WanderPaws.Application.DTOs;
using WanderPaws.Implementation.Lookup.Queries;

namespace WanderPaws.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupController(IMediator mediator) : ControllerBase
    {
        //[HttpGet("pet-types")]
        //public async Task<PetDto> GetPetTypes(CancellationToken ct)
        //{
        //    return await mediator.Send(new GetPetByIdQuery { PetId = petId }, ct);
        //}

        //[HttpGet("breeds")]
        //public async Task<PetDto> GetBreeds(CancellationToken ct)
        //{
        //    return await mediator.Send(new GetPetByIdQuery { PetId = petId }, ct);
        //}

        //[HttpGet("pet-genders")]
        //public async Task<PetDto> GetPetGenders(CancellationToken ct)
        //{
        //    return await mediator.Send(new GetPetByIdQuery { PetId = petId }, ct);
        //}

        //[HttpGet("pet-age")]
        //public async Task<PetDto> GetPetAges(CancellationToken ct)
        //{
        //    return await mediator.Send(new GetPetByIdQuery { PetId = petId }, ct);
        //}

        //[HttpGet("pet-sizes")]
        //public async Task<PetDto> GetPetSizes(CancellationToken ct)
        //{
        //    return await mediator.Send(new GetPetByIdQuery { PetId = petId }, ct);
        //}

        [HttpGet("pet-lookups")]
        public async Task<PetLookupDto> GetPetLookups(CancellationToken ct)
        {
            return await mediator.Send(new GetPetLookupsQuery { }, ct);
        }

        [HttpGet("pet-breeds/{petTypeId}")]
        public async Task<List<BreedDto>> GetBreedsByPetTypeIdAsync(int petTypeId, CancellationToken ct)
        {
            return await mediator.Send(new GetBreedsByPetTypeIdQuery { PetTypeId = petTypeId }, ct);
        }
    }
}
