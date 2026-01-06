using MediatR;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Command
{
    public class ResolvePetListingCommand : IRequest<Unit>
    {
        public int PetListingId { get; set; }
    }

    public class ResolvePetListingCommandHandler(IPetListingService petListingService) : IRequestHandler<ResolvePetListingCommand, Unit>
    {
        public async Task<Unit> Handle(ResolvePetListingCommand request, CancellationToken cancellationToken)
        {
            await petListingService.ResolvePetListingAsync(request.PetListingId, cancellationToken);

            return Unit.Value;
        }
    }
}
