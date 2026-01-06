using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Query
{
    public class GetPetListingsByPetIdQuery : IRequest<List<PetListingDto>>
    {
        public int PetId { get; set; }
    }

    public class GetPetListingByPetIdQueryHandler(IPetListingService petListingService) : IRequestHandler<GetPetListingsByPetIdQuery, List<PetListingDto>>
    {
        public async Task<List<PetListingDto>> Handle(GetPetListingsByPetIdQuery request, CancellationToken cancellationToken)
        {
            return await petListingService.GetPetListingsByPetIdAsync(request.PetId, cancellationToken);
        }
    }
}
