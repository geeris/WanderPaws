using Microsoft.EntityFrameworkCore;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;
using WanderPaws.DataAccess;

namespace WanderPaws.Implementation.Services
{
    public class PetService(WanderPawsContext dbContext, IQrCodeService qrCodeService) : IPetService
    {
        public async Task<PetDto> CreatePetAsync(UpsertPetDto pet, CancellationToken ct)
        { // TO DO: validation for foreign key inputs
            var qrCodeId = GenerateUniquePetQrCodeId();

            var newPet = new Domain.Entities.Pet
            {
                Name = pet.Name,
                OwnerId = pet.OwnerId, // TO DO: should we take logged user id????
                PetTypeId = pet.PetTypeId,
                BreedId = pet.BreedId,
                GenderId = pet.GenderId,
                AgeId = pet.AgeId,
                SizeId = pet.SizeId,
                QrCodeId = qrCodeId,
                ImageUrl = pet.ImageUrl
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
                .SingleAsync(ct);

            var newPetDto = new PetDto
            {
                Id = newPetEntity.Id,
                Name = newPetEntity.Name,
                PetType = newPetEntity.PetType.Name,
                PetTypeId = newPetEntity.PetTypeId,
                Breed = newPetEntity.Breed.Name,
                BreedId = newPetEntity.BreedId,
                Gender = newPetEntity.Gender.Name,
                GenderId = newPetEntity.GenderId,
                Age = newPetEntity.Age.Name,
                AgeId = newPetEntity.AgeId,
                Size = newPetEntity.Size.Name,
                SizeId = newPetEntity.SizeId,
                ImageUrl = newPetEntity.ImageUrl,
                QrCodeBase64 = qrCodeService.GenerateQrCodeBase64($"https://127.0.0.1:4200/pets/{newPetEntity.QrCodeId}")
            };

            //QrCodeBase64 = qrCodeService.GenerateQrCodeBase64($"{appSettings.BaseUrl}/pets/{p.QrCodeId}")

            return newPetDto;
        }

        public async Task<bool> DeactivatePetAsync(int petId, CancellationToken ct)
        {
            var pet = await dbContext.Pets
                .SingleAsync(p => p.Id == petId, ct);

            pet.IsActive = false;

            await dbContext.SaveChangesAsync(ct);

            return true;
        }

        public async Task<PetDto> GetPetByIdAsync(int petId, CancellationToken ct)
        {
            var pet = await dbContext.Pets
                .Where(p => p.Id == petId)
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    OwnerId = p.OwnerId,
                    OwnerName = p.Owner.FullName,
                    PetType = p.PetType.Name,
                    Breed = p.Breed.Name,
                    Gender = p.Gender.Name,
                    Age = p.Age.Name,
                    Size = p.Size.Name,
                    ImageUrl = p.ImageUrl
                })
                .SingleAsync(ct);

            return pet;
        }

        public async Task<PetDto> GetPetByQrCodeAsync(string petQrCodeId, CancellationToken ct)
        {
            var pet = await dbContext.Pets
                .Where(p => p.QrCodeId == petQrCodeId)
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    OwnerId = p.OwnerId,
                    OwnerName = p.Owner.FullName,
                    PetType = p.PetType.Name,
                    Breed = p.Breed.Name,
                    Gender = p.Gender.Name,
                    Age = p.Age.Name,
                    Size = p.Size.Name,
                    ImageUrl = p.ImageUrl
                })
                .SingleAsync(ct);

            return pet;
        }

        public async Task<List<PetDto>> GetPetsByOwnerAsync(int ownerId, CancellationToken ct)
        {
            var pets = await dbContext.Pets
                .Include(p => p.PetType)
                .Include(p => p.Breed)
                .Include(p => p.Gender)
                .Include(p => p.Age)
                .Include(p => p.Size)
                .Where(p => p.OwnerId == ownerId)
                .AsNoTracking()
                .ToListAsync(ct);

            var petss = pets
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PetTypeId = p.PetType.Id,
                    PetType = p.PetType.Name,
                    BreedId = p.Breed.Id,
                    Breed = p.Breed.Name,
                    GenderId = p.Gender.Id,
                    Gender = p.Gender.Name,
                    AgeId = p.Age.Id,
                    Age = p.Age.Name,
                    SizeId = p.Size.Id,
                    Size = p.Size.Name,
                    ImageUrl = p.ImageUrl,
                    QrCodeBase64 = qrCodeService.GenerateQrCodeBase64($"https://127.0.0.1:4200/pets/{p.QrCodeId}")
                })
                .OrderBy(p => p.Name)
                .ToList();

            return petss;
        }

        public async Task<PetDto> UpdatePetAsync(UpsertPetDto pet, CancellationToken ct)
        {
            var petToUpdate = await dbContext.Pets
                .FirstAsync(p => p.Id == pet.Id, ct);

            petToUpdate.Name = pet.Name;
            petToUpdate.PetTypeId = pet.PetTypeId;
            petToUpdate.BreedId = pet.BreedId;
            petToUpdate.GenderId = pet.GenderId;
            petToUpdate.AgeId = pet.AgeId;
            petToUpdate.SizeId = pet.SizeId;
            petToUpdate.ImageUrl = pet.ImageUrl;

            await dbContext.SaveChangesAsync(ct);

            var updatedPet = await dbContext.Pets
                .Include(p => p.PetType)
                .Include(p => p.Breed)
                .Include(p => p.Gender)
                .Include(p => p.Age)
                .Include(p => p.Size)
                .Where(p => p.Id == pet.Id)
                .Select(p => new PetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PetType = p.PetType.Name,
                    PetTypeId = p.PetTypeId,
                    Breed = p.Breed.Name,
                    BreedId = p.BreedId,
                    Gender = p.Gender.Name,
                    GenderId = p.GenderId,
                    Age = p.Age.Name,
                    AgeId = p.AgeId,
                    Size = p.Size.Name,
                    SizeId = p.SizeId,
                    ImageUrl = p.ImageUrl
                })
                .SingleAsync(ct);

            updatedPet.QrCodeBase64 = qrCodeService.GenerateQrCodeBase64($"https://127.0.0.1:4200/pets/{petToUpdate.QrCodeId}");

            return updatedPet;
        }

        public static string GenerateUniquePetQrCodeId()
        {
            return $"PET-{Guid.NewGuid():N}".ToUpper();
        }
    }
}
