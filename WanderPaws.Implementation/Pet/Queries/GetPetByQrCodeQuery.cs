using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Pet.Queries
{
    public class GetPetByQrCodeQuery : IRequest<PetDto>
    {
        public string PetQrCodeId { get; set; }
    }

    public class GetPetByQrCodeQueryHandler(IPetService petService) : IRequestHandler<GetPetByQrCodeQuery, PetDto>
    {
        public async Task<PetDto> Handle(GetPetByQrCodeQuery request, CancellationToken cancellationToken)
        {
            return await petService.GetPetByQrCodeAsync(request.PetQrCodeId, cancellationToken);
        }
    }
}
