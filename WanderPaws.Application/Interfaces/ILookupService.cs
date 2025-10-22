using WanderPaws.Application.DTOs;

namespace WanderPaws.Application.Interfaces
{
    public interface ILookupService
    {
        Task<List<PetTypeDto>> GetPetTypesAsync(CancellationToken ct);
        Task<List<BreedDto>> GetBreedsAsync(CancellationToken ct);
        Task<List<PetGenderDto>> GetPetGendersAsync(CancellationToken ct);
        Task<List<PetAgeDto>> GetPetAgesAsync(CancellationToken ct);
        Task<List<PetSizeDto>> GetPetSizesAsync(CancellationToken ct);
        Task<PetLookupDto> GetPetLookupsAsync(CancellationToken ct);
    }
}
