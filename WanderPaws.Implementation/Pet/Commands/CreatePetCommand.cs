using MediatR;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Pet.Commands
{
    public class CreatePetCommand : IRequest<PetDto>
    {
        public string Name { get; set; }
        public int OwnerId { get; set; }
        public int PetTypeId { get; set; }
        public int BreedId { get; set; }
        public int GenderId { get; set; }
        public int AgeId { get; set; }
        public int SizeId { get; set; }
        public string ImageUrl { get; set; }
    }

    public class CreatePetCommandHandler(IPetService petService, ICurrentUserService currentUserService) : IRequestHandler<CreatePetCommand, PetDto>
    {
        public Task<PetDto> Handle(CreatePetCommand request, CancellationToken cancellationToken)
        {
            var petToCreate = new UpsertPetDto
            {
                Name = request.Name,
                OwnerId = currentUserService.UserId,
                PetTypeId = request.PetTypeId,
                BreedId = request.BreedId,
                GenderId = request.GenderId,
                AgeId = request.AgeId,
                SizeId = request.SizeId,
                ImageUrl = request.ImageUrl
            };

            return petService.CreatePetAsync(petToCreate, cancellationToken);
        }
    }
}
