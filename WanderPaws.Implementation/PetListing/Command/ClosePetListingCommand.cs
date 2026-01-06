using MediatR;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Command
{
    public class ClosePetListingCommand : IRequest<Unit>
    {
        public int PetListingId { get; set; }
    }

    public class ClosePetListingCommandHandler(IPetListingService petListingService) : IRequestHandler<ClosePetListingCommand, Unit>
    {
        public async Task<Unit> Handle(ClosePetListingCommand request, CancellationToken cancellationToken)
        {
            await petListingService.ClosePetListingAsync(request.PetListingId, cancellationToken);

            return Unit.Value;
        }
    }
}
