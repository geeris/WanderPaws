using Microsoft.EntityFrameworkCore;
using WanderPaws.Application;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;
using WanderPaws.DataAccess;

namespace WanderPaws.Implementation.Services
{
    public class PetListingService(WanderPawsContext dbContext) : IPetListingService
    {
        public async Task<List<PetListingDto>> GetPetListingsAsync(CancellationToken ct)
        {
            var petListings = await dbContext.PetListings
                .Select(pl => new PetListingDto
                {
                    Id = pl.Id,
                    TypeId = pl.TypeId,
                    TypeName = pl.Type.Name,
                    UserDetails = new UserDto
                    {
                        Id = pl.UserId,
                        FullName = pl.User.FullName,
                        Email = pl.User.Email,
                        PhoneNumber = pl.User.PhoneNumber,
                        Address = pl.User.Address,
                        Municipality = pl.User.Municipality,
                        ZipCode = pl.User.ZipCode
                    },
                    PetDetails = new PetDto
                    {
                        Id = pl.Id,
                        Name = pl.Pet.Name,
                        PetTypeId = pl.Pet.PetTypeId,
                        PetType = pl.Pet.PetType.Name,
                        BreedId = pl.Pet.BreedId,
                        Breed = pl.Pet.Breed.Name,
                        GenderId = pl.Pet.GenderId,
                        Gender = pl.Pet.Gender.Name,
                        AgeId = pl.Pet.AgeId,
                        Age = pl.Pet.Age.Name,
                        SizeId = pl.Pet.SizeId,
                        Size = pl.Pet.Size.Name,
                        ImageUrl = pl.Pet.ImageUrl
                    },
                    Title = pl.Title,
                    Desription = pl.Description,
                    StatusId = pl.StatusId,
                    StatusName = pl.Status.Name,
                    ImageUrl = pl.ImageUrl,
                    CreatedAt = pl.CreatedAt
                })
                .ToListAsync(ct);

            return petListings;
        }

        public async Task<PetListingDto> GetPetListingByIdAsync(int petListingId, CancellationToken ct)
        {
            var petListing = await dbContext.PetListings
                .Include(pl => pl.Type)
                .Include(pl => pl.User)
                .Include(pl => pl.Pet).ThenInclude(p => p.PetType)
                .Include(pl => pl.Pet).ThenInclude(p => p.Breed)
                .Include(pl => pl.Pet).ThenInclude(p => p.Gender)
                .Include(pl => pl.Pet).ThenInclude(p => p.Age)
                .Include(pl => pl.Pet).ThenInclude(p => p.Size)
                .Include(pl => pl.Status)
                .Where(pl => pl.Id == petListingId)
                .Select(pl => new PetListingDto
                {
                    Id = pl.Id,
                    TypeId = pl.TypeId,
                    TypeName = pl.Type.Name,
                    UserDetails = new UserDto
                    {
                        Id = pl.UserId,
                        FullName = pl.User.FullName,
                        Email = pl.User.Email,
                        PhoneNumber = pl.User.PhoneNumber,
                        Address = pl.User.Address,
                        Municipality = pl.User.Municipality,
                        ZipCode = pl.User.ZipCode
                    },
                    PetDetails = new PetDto
                    {
                        Id = pl.Id,
                        Name = pl.Pet.Name,
                        PetTypeId = pl.Pet.PetTypeId,
                        PetType = pl.Pet.PetType.Name,
                        BreedId = pl.Pet.BreedId,
                        Breed = pl.Pet.Breed.Name,
                        GenderId = pl.Pet.GenderId,
                        Gender = pl.Pet.Gender.Name,
                        AgeId = pl.Pet.AgeId,
                        Age = pl.Pet.Age.Name,
                        SizeId = pl.Pet.SizeId,
                        Size = pl.Pet.Size.Name,
                        ImageUrl = pl.Pet.ImageUrl
                    },
                    Title = pl.Title,
                    Desription = pl.Description,
                    StatusId = pl.StatusId,
                    StatusName = pl.Status.Name,
                    ImageUrl = pl.ImageUrl
                })
                .SingleAsync(ct);

            return petListing;
        }

        public async Task<List<PetListingDto>> GetPetListingsByPetIdAsync(int petId, CancellationToken ct)
        {
            var petListings = await dbContext.PetListings
                .Where(pl => pl.PetId == petId)
                .Select(pl => new PetListingDto
                {
                    Id = pl.Id,
                    TypeId = pl.TypeId,
                    TypeName = pl.Type.Name,
                    UserDetails = new UserDto
                    {
                        Id = pl.UserId,
                        FullName = pl.User.FullName,
                        Email = pl.User.Email,
                        PhoneNumber = pl.User.PhoneNumber,
                        Address = pl.User.Address,
                        Municipality = pl.User.Municipality,
                        ZipCode = pl.User.ZipCode
                    },
                    PetDetails = new PetDto
                    {
                        Id = pl.PetId,
                        Name = pl.Pet.Name,
                        PetTypeId = pl.Pet.PetTypeId,
                        PetType = pl.Pet.PetType.Name,
                        BreedId = pl.Pet.BreedId,
                        Breed = pl.Pet.Breed.Name,
                        GenderId = pl.Pet.GenderId,
                        Gender = pl.Pet.Gender.Name,
                        AgeId = pl.Pet.AgeId,
                        Age = pl.Pet.Age.Name,
                        SizeId = pl.Pet.SizeId,
                        Size = pl.Pet.Size.Name,
                        ImageUrl = pl.Pet.ImageUrl
                    },
                    Title = pl.Title,
                    Desription = pl.Description,
                    StatusId = pl.StatusId,
                    StatusName = pl.Status.Name,
                    CreatedAt = pl.CreatedAt,
                    ModifiedAt = pl.ModifiedAt,
                    ImageUrl = pl.ImageUrl
                })
                .ToListAsync(ct);

            return petListings;
        }

        public async Task<List<PetListingDto>> GetPetListingsByUserIdAsync(int userId, CancellationToken ct)
        {
            var petListings = await dbContext.PetListings
                .Where(pl => pl.UserId == userId)
                .Select(pl => new PetListingDto
                {
                    Id = pl.Id,
                    TypeId = pl.TypeId,
                    TypeName = pl.Type.Name,
                    UserDetails = new UserDto
                    {
                        Id = pl.UserId,
                        FullName = pl.User.FullName,
                        Email = pl.User.Email,
                        PhoneNumber = pl.User.PhoneNumber,
                        Address = pl.User.Address,
                        Municipality = pl.User.Municipality,
                        ZipCode = pl.User.ZipCode
                    },
                    PetDetails = new PetDto
                    {
                        Id = pl.Id,
                        Name = pl.Pet.Name,
                        PetTypeId = pl.Pet.PetTypeId,
                        PetType = pl.Pet.PetType.Name,
                        BreedId = pl.Pet.BreedId,
                        Breed = pl.Pet.Breed.Name,
                        GenderId = pl.Pet.GenderId,
                        Gender = pl.Pet.Gender.Name,
                        AgeId = pl.Pet.AgeId,
                        Age = pl.Pet.Age.Name,
                        SizeId = pl.Pet.SizeId,
                        Size = pl.Pet.Size.Name,
                        ImageUrl = pl.Pet.ImageUrl
                    },
                    Title = pl.Title,
                    Desription = pl.Description,
                    StatusId = pl.StatusId,
                    StatusName = pl.Status.Name,
                    CreatedAt = pl.CreatedAt,
                    ModifiedAt = pl.ModifiedAt,
                    ImageUrl = pl.ImageUrl
                })
                .ToListAsync(ct);

            return petListings;
        }

        public async Task<PetListingDto> CreatePetListingAsync(UpsertPetListingDto petListing, CancellationToken ct)
        {
            var newPetListing = new Domain.Entities.PetListing
            {
                TypeId = petListing.TypeId,
                UserId = petListing.UserId,
                PetId = petListing.PetId,
                Title = petListing.Title,
                Description = petListing.Desription,
                StatusId = (int)ePetListingStatus.Active,
                ImageUrl = petListing.ImageUrl
            };

            dbContext.PetListings.Add(newPetListing);

            await dbContext.SaveChangesAsync(ct);

            var newPetListingEntity = await dbContext.PetListings
                .Include(pl => pl.Type)
                .Include(pl => pl.User)
                .Include(pl => pl.Pet).ThenInclude(p => p.PetType)
                .Include(pl => pl.Pet).ThenInclude(p => p.Breed)
                .Include(pl => pl.Pet).ThenInclude(p => p.Gender)
                .Include(pl => pl.Pet).ThenInclude(p => p.Age)
                .Include(pl => pl.Pet).ThenInclude(p => p.Size)
                .Include(pl => pl.Status)
                .Where(pl => pl.Id == newPetListing.Id)
                .SingleAsync(ct);

            var newPetListingDto = new PetListingDto
            {
                Id = newPetListingEntity.Id,
                TypeId = newPetListingEntity.TypeId,
                TypeName = newPetListingEntity.Type.Name,
                UserDetails = new UserDto
                {
                    Id = newPetListingEntity.UserId,
                    FullName = newPetListingEntity.User.FullName,
                    Email = newPetListingEntity.User.Email,
                    PhoneNumber = newPetListingEntity.User.PhoneNumber,
                    Address = newPetListingEntity.User.Address,
                    Municipality = newPetListingEntity.User.Municipality,
                    ZipCode = newPetListingEntity.User.ZipCode
                },
                PetDetails = new PetDto
                {
                    Id = newPetListingEntity.Id,
                    Name = newPetListingEntity.Pet.Name,
                    PetTypeId = newPetListingEntity.Pet.PetTypeId,
                    PetType = newPetListingEntity.Pet.PetType.Name,
                    BreedId = newPetListingEntity.Pet.BreedId,
                    Breed = newPetListingEntity.Pet.Breed.Name,
                    GenderId = newPetListingEntity.Pet.GenderId,
                    Gender = newPetListingEntity.Pet.Gender.Name,
                    AgeId = newPetListingEntity.Pet.AgeId,
                    Age = newPetListingEntity.Pet.Age.Name,
                    SizeId = newPetListingEntity.Pet.SizeId,
                    Size = newPetListingEntity.Pet.Size.Name,
                    ImageUrl = newPetListingEntity.Pet.ImageUrl
                },
                Title = newPetListingEntity.Title,
                Desription = newPetListingEntity.Description,
                StatusId = newPetListingEntity.StatusId,
                StatusName = newPetListingEntity.Status.Name,
                CreatedAt = newPetListingEntity.CreatedAt,
                ModifiedAt = newPetListingEntity.ModifiedAt,
                ImageUrl = newPetListingEntity.ImageUrl
            };

            return newPetListingDto;
        }

        public async Task<PetListingDto> UpdatePetListingAsync(UpsertPetListingDto petListing, CancellationToken ct)
        {
            var petListingToUpdate = await dbContext.PetListings
               .FirstAsync(pl => pl.Id == petListing.Id, ct);

            petListingToUpdate.TypeId = petListing.TypeId;
            petListingToUpdate.PetId = petListing.PetId;
            petListingToUpdate.Title = petListing.Title;
            petListingToUpdate.Description = petListing.Desription;
            petListingToUpdate.ImageUrl = petListing.ImageUrl;

            await dbContext.SaveChangesAsync(ct);

            var updatedPetListing = await dbContext.PetListings
                .Where(pl => pl.Id == petListing.Id)
                .Select(pl => new PetListingDto
                {
                    Id = pl.Id,
                    TypeId = pl.TypeId,
                    TypeName = pl.Type.Name,
                    UserDetails = new UserDto
                    {
                        Id = pl.UserId,
                        FullName = pl.User.FullName,
                        Email = pl.User.Email,
                        PhoneNumber = pl.User.PhoneNumber,
                        Address = pl.User.Address,
                        Municipality = pl.User.Municipality,
                        ZipCode = pl.User.ZipCode
                    },
                    PetDetails = new PetDto
                    {
                        Id = pl.Id,
                        Name = pl.Pet.Name,
                        PetTypeId = pl.Pet.PetTypeId,
                        PetType = pl.Pet.PetType.Name,
                        BreedId = pl.Pet.BreedId,
                        Breed = pl.Pet.Breed.Name,
                        GenderId = pl.Pet.GenderId,
                        Gender = pl.Pet.Gender.Name,
                        AgeId = pl.Pet.AgeId,
                        Age = pl.Pet.Age.Name,
                        SizeId = pl.Pet.SizeId,
                        Size = pl.Pet.Size.Name,
                        ImageUrl = pl.Pet.ImageUrl
                    },
                    Title = pl.Title,
                    Desription = pl.Description,
                    StatusId = pl.StatusId,
                    StatusName = pl.Status.Name,
                    CreatedAt = pl.CreatedAt,
                    ModifiedAt = pl.ModifiedAt,
                    ImageUrl = pl.ImageUrl
                })
                .SingleAsync(ct);

            return updatedPetListing;
        }

        public async Task<bool> ResolvePetListingAsync(int petListingId, CancellationToken ct)
        {
            var petListing = await dbContext.PetListings
               .SingleAsync(pl => pl.Id == petListingId, ct);

            petListing.StatusId = (int)ePetListingStatus.Resolved;

            await dbContext.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> ClosePetListingAsync(int petListingId, CancellationToken ct)
        {
            var petListing = await dbContext.PetListings
               .SingleAsync(pl => pl.Id == petListingId, ct);

            petListing.StatusId = (int)ePetListingStatus.Closed;

            await dbContext.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeactivatePetListingAsync(int petListingId, CancellationToken ct)
        {
            var petListing = await dbContext.PetListings
                .SingleAsync(pl => pl.Id == petListingId, ct);

            petListing.IsActive = false;

            await dbContext.SaveChangesAsync(ct);

            return true;
        }
    }
}
