using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Lookup.Queries
{
    public class GetPetLookupsQuery : IRequest<PetLookupDto>
    {
    }

    public class GetPetLookupsQueryHandler(ILookupService lookupService) : IRequestHandler<GetPetLookupsQuery, PetLookupDto>
    {
        public async Task<PetLookupDto> Handle(GetPetLookupsQuery request, CancellationToken cancellationToken)
        {
            return await lookupService.GetPetLookupsAsync(cancellationToken);
        }
    }
}
