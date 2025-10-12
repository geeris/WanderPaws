using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Pet.Queries
{
    public class GetPetByIdQuery : IRequest<PetDto>
    {
        public int PetId { get; set; }
    }

    public class GetPetByIdQueryHandler(IPetService petService) : IRequestHandler<GetPetByIdQuery, PetDto>
    {
        public async Task<PetDto> Handle(GetPetByIdQuery request, CancellationToken cancellationToken)
        {
            var pet = await petService.GetPetByIdAsync(request.PetId, cancellationToken);

            return pet;
        }
    }
}
