using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Query
{
    public class GetPetListingByIdQuery : IRequest<PetListingDto>
    {
        public int PetListingId { get; set; }
    }

    public class GetPetListingByIdQueryHandler(IPetListingService petListingService) : IRequestHandler<GetPetListingByIdQuery, PetListingDto>
    {
        public async Task<PetListingDto> Handle(GetPetListingByIdQuery request, CancellationToken cancellationToken)
        {
            return await petListingService.GetPetListingByIdAsync(request.PetListingId, cancellationToken);
        }
    }
}
