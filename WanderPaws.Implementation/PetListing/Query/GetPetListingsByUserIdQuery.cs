using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Query
{
    public class GetPetListingsByUserIdQuery : IRequest<List<PetListingDto>>
    {
        public int UserId { get; set; }
    }

    public class GetPetListingsByUserIdQueryHandler(IPetListingService petListingService) : IRequestHandler<GetPetListingsByUserIdQuery, List<PetListingDto>>
    {
        public async Task<List<PetListingDto>> Handle(GetPetListingsByUserIdQuery request, CancellationToken cancellationToken)
        {
            return await petListingService.GetPetListingsByUserIdAsync(request.UserId, cancellationToken);
        }
    }
}
