using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Query
{
    public class GetPetListingsQuery : IRequest<List<PetListingDto>>
    {
    }

    public class GetPetListingsQueryHandler(IPetListingService petListingService) : IRequestHandler<GetPetListingsQuery, List<PetListingDto>>
    {
        public async Task<List<PetListingDto>> Handle(GetPetListingsQuery request, CancellationToken cancellationToken)
        {
            return await petListingService.GetPetListingsAsync(cancellationToken);
        }
    }
}
