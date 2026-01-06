using MediatR;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Command
{
    public class DeactivatePetListingCommand : IRequest<Unit>
    {
        public int PetListingId { get; set; }
    }

    public class DeactivatePetListingCommandHandler(IPetListingService petListingService) : IRequestHandler<DeactivatePetListingCommand, Unit>
    {
        public async Task<Unit> Handle(DeactivatePetListingCommand request, CancellationToken cancellationToken)
        {
            await petListingService.DeactivatePetListingAsync(request.PetListingId, cancellationToken);

            return Unit.Value;
        }
    }
}
