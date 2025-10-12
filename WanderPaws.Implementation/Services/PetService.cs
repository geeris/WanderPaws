using Microsoft.EntityFrameworkCore;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;
using WanderPaws.DataAccess;

namespace WanderPaws.Implementation.Services
{
    public class PetService(WanderPawsContext dbContext) : IPetService
    {
        public async Task<PetDto> CreatePetAsync(UpsertPetDto pet, CancellationToken ct)
        { // TO DO: validation for foreign key inputs
            var newPet = new Domain.Entities.Pet
            {
                Name = pet.Name,
                PetTypeId = pet.PetTypeId,
                BreedId = pet.BreedId,
                GenderId = pet.GenderId,
                AgeId = pet.AgeId,
                SizeId = pet.SizeId,
                ImageUrl = pet?.ImageUrl
            };

            dbContext.Pets.Add(newPet);

            await dbContext.SaveChangesAsync(ct);

            var newPetEntity = await dbContext.Pets
                .Include(p => p.PetType)
                .Include(p => p.Breed)
                .Include(p => p.Gender)
                .Include(p => p.Age)
                .Include(p => p.Size)
                .Where(p => p.Id == newPet.Id)
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PetType = p.PetType.Name,
                    Breed = p.Breed.Name,
                    Gender = p.Gender.Name,
                    Age = p.Age.Name,
                    Size = p.Size.Name,
                    ImageUrl = p.ImageUrl,
                    QrCodeId = p.QrCodeId
                })
            .SingleAsync(ct);

            return newPetEntity;
        }

        public async Task<bool> DeactivatePetAsync(int petId, CancellationToken ct)
        {
            var pet = await dbContext.Pets.SingleAsync(p => p.Id == petId, ct);

            pet.IsActive = false;

            await dbContext.SaveChangesAsync(ct);

            return true;
        }

        public async Task<PetDto> GetPetByIdAsync(int petId, CancellationToken ct)
        {
            var pet = await dbContext.Pets
                .Include(p => p.PetType)
                .Include(p => p.Breed)
                .Include(p => p.Gender)
                .Include(p => p.Age)
                .Include(p => p.Size)
                .Where(p => p.Id == petId)
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PetType = p.PetType.Name,
                    Breed = p.Breed.Name,
                    Gender = p.Gender.Name,
                    Age = p.Age.Name,
                    Size = p.Size.Name,
                    ImageUrl = p.ImageUrl,
                    QrCodeId = p.QrCodeId
                })
                .SingleAsync(ct);

            return pet;
        }

        public async Task<List<PetDto>> GetPetsByOwnerAsync(int ownerId, CancellationToken ct)
        {
            var pets = await dbContext.Pets
                .Include(p => p.PetType)
                .ThenInclude(p => p.Breeds)
                .Include(p => p.Gender)
                .Include(p => p.Age)
                .Include(p => p.Size)
                .Where(p => p.OwnerId == ownerId)
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PetType = p.PetType.Name,
                    Breed = p.Breed.Name,
                    Gender = p.Gender.Name,
                    Age = p.Age.Name,
                    Size = p.Size.Name,
                    ImageUrl = p.ImageUrl,
                    QrCodeId = p.QrCodeId
                })
                .ToListAsync(ct);

            return pets;
        }

        public async Task<PetDto> UpdatePetAsync(UpsertPetDto pet, CancellationToken ct)
        {
            var petToUpdate = await dbContext.Pets
                .Include(p => p.PetType)
                .Include(p => p.Breed)
                .Include(p => p.Gender)
                .Include(p => p.Age)
                .Include(p => p.Size)
                .Where(p => p.Id == pet.Id)
                .SingleAsync(ct);

            petToUpdate.Name = pet.Name;
            petToUpdate.PetTypeId = pet.PetTypeId;
            petToUpdate.BreedId = pet.BreedId;
            petToUpdate.GenderId = pet.GenderId;
            petToUpdate.AgeId = pet.AgeId;
            petToUpdate.SizeId = pet.SizeId;
            petToUpdate.ImageUrl = pet.ImageUrl;

            await dbContext.SaveChangesAsync(ct);

            var updatedPet = new PetDto
            {
                Id = petToUpdate.Id,
                Name = petToUpdate.Name,
                PetType = petToUpdate.PetType.Name,
                Breed = petToUpdate.Breed.Name,
                Gender = petToUpdate.Gender.Name,
                Age = petToUpdate.Age.Name,
                Size = petToUpdate.Size.Name,
                ImageUrl = petToUpdate.ImageUrl,
                QrCodeId = petToUpdate.QrCodeId,
            };

            return updatedPet;
        }
    }
}
