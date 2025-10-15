using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Pet.Commands
{
    public class UpdatePetCommand : IRequest<PetDto>
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int OwnerId { get; set; }
        public int PetTypeId { get; set; }
        public int BreedId { get; set; }
        public int GenderId { get; set; }
        public int AgeId { get; set; }
        public int SizeId { get; set; }
        public string ImageUrl { get; set; }
    }

    public class UpdatePetCommandHandler(IPetService petService) : IRequestHandler<UpdatePetCommand, PetDto>
    {
        public Task<PetDto> Handle(UpdatePetCommand request, CancellationToken cancellationToken)
        {
            var petToUpdate = new UpsertPetDto
            {
                Id = request.Id,
                Name = request.Name,
                PetTypeId = request.PetTypeId,
                BreedId = request.BreedId,
                GenderId = request.GenderId,
                AgeId = request.AgeId,
                SizeId = request.SizeId,
                ImageUrl = request.ImageUrl
            };

            return petService.UpdatePetAsync(petToUpdate, cancellationToken);
        }
    }
}
