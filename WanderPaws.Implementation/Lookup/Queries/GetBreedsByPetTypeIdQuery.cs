using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Lookup.Queries
{
    public class GetBreedsByPetTypeIdQuery : IRequest<List<BreedDto>>
    {
        public int PetTypeId { get; set; }
    }

    public class GetBreedsByPetTypeIdQueryHandler(ILookupService lookupService) : IRequestHandler<GetBreedsByPetTypeIdQuery, List<BreedDto>>
    {
        public async Task<List<BreedDto>> Handle(GetBreedsByPetTypeIdQuery request, CancellationToken cancellationToken)
        {
            return await lookupService.GetBreedsByPetTypeIdAsync(request.PetTypeId, cancellationToken);
        }
    }
}
