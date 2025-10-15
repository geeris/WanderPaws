using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Pet.Queries
{
    public class GetPetsByOwnerQuery : IRequest<List<PetDto>>
    {
        public int OwnerId { get; set; }
    }

    public class GetPetsByOwnerQueryHandler(IPetService petService) : IRequestHandler<GetPetsByOwnerQuery, List<PetDto>>
    {
        public Task<List<PetDto>> Handle(GetPetsByOwnerQuery request, CancellationToken cancellationToken)
        {
            return petService.GetPetsByOwnerAsync(request.OwnerId, cancellationToken);
        }
    }
}
