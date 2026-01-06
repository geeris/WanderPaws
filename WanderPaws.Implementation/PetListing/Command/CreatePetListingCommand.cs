using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Command
{
    public class CreatePetListingCommand : IRequest<PetListingDto>
    {
        public int TypeId { get; set; }
        public int PetId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }

    public class CreatePetListingCommandHandler(IPetListingService petListingService, ICurrentUserService currentUserService) : IRequestHandler<CreatePetListingCommand, PetListingDto>
    {
        public Task<PetListingDto> Handle(CreatePetListingCommand request, CancellationToken cancellationToken)
        {
            var petListingToCreate = new UpsertPetListingDto
            {
                TypeId = request.TypeId,
                UserId = currentUserService.UserId,
                PetId = request.PetId,
                Title = request.Title,
                Desription = request.Description,
                ImageUrl = request.ImageUrl
            };

            return petListingService.CreatePetListingAsync(petListingToCreate, cancellationToken);
        }
    }
}
