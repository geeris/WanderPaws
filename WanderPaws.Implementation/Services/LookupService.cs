using Microsoft.EntityFrameworkCore;
using WanderPaws.Application.DTOs;
using WanderPaws.Application.Interfaces;
using WanderPaws.DataAccess;

namespace WanderPaws.Implementation.Services
{
    public class LookupService(WanderPawsContext dbContext) : ILookupService
    {
        public async Task<List<PetTypeDto>> GetPetTypesAsync(CancellationToken ct)
        {
            return await dbContext.PetTypes
                .Select(pt => new PetTypeDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync(ct);
        }

        public async Task<List<BreedDto>> GetBreedsAsync(CancellationToken ct)
        {
            return await dbContext.Breeds
                .Select(pt => new BreedDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync(ct);
        }

        public async Task<List<BreedDto>> GetBreedsByPetTypeIdAsync(int petTypeId, CancellationToken ct)
        {
            return await dbContext.Breeds
                .Where(b => b.PetTypeId == petTypeId)
                .Select(pt => new BreedDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync(ct);
        }

        public async Task<List<PetGenderDto>> GetPetGendersAsync(CancellationToken ct)
        {
            return await dbContext.PetGenders
                .Select(pt => new PetGenderDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync(ct);
        }

        public async Task<List<PetAgeDto>> GetPetAgesAsync(CancellationToken ct)
        {
            return await dbContext.PetAges
                .Select(pt => new PetAgeDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync(ct);
        }

        public async Task<List<PetSizeDto>> GetPetSizesAsync(CancellationToken ct)
        {
            return await dbContext.PetSizes
                .Select(pt => new PetSizeDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync(ct);
        }

        public async Task<PetLookupDto> GetPetLookupsAsync(CancellationToken ct)
        {
            return new PetLookupDto
            {
                PetTypes = await GetPetTypesAsync(ct),
                Breeds = await GetBreedsAsync(ct),
                Genders = await GetPetGendersAsync(ct),
                Ages = await GetPetAgesAsync(ct),
                Sizes = await GetPetSizesAsync(ct)
            };
        }
    }
}
