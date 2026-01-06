using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.PetListing.Command
{
    public class UpdatePetListingCommand : IRequest<PetListingDto>
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public int PetId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; }
        public string ImageUrl { get; set; }
    }

    public class UpdatePetListingCommandHandler(IPetListingService petListingService) : IRequestHandler<UpdatePetListingCommand, PetListingDto>
    {
        public Task<PetListingDto> Handle(UpdatePetListingCommand request, CancellationToken cancellationToken)
        {
            var petListingToUpdate = new UpsertPetListingDto
            {
                Id = request.Id,
                TypeId = request.TypeId,
                PetId = request.PetId,
                Title = request.Title,
                Desription = request.Description,
                StatusId = request.StatusId,
                ImageUrl = request.ImageUrl
            };

            return petListingService.UpdatePetListingAsync(petListingToUpdate, cancellationToken);
        }
    }
}
