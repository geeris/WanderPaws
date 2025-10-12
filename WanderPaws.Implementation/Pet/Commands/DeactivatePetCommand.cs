using MediatR;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Pet.Commands
{
    public class DeactivatePetCommand : IRequest<Unit>
    {
        public int PetId { get; set; }
    }

    public class DeactivatePetCommandHandler(IPetService petService) : IRequestHandler<DeactivatePetCommand, Unit>
    {
        public async Task<Unit> Handle(DeactivatePetCommand request, CancellationToken cancellationToken)
        {
            await petService.DeactivatePetAsync(request.PetId, cancellationToken);

            return Unit.Value;
        }
    }
}
