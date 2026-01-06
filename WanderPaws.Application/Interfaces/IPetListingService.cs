using WanderPaws.Application.DTOs;

namespace WanderPaws.Application.Interfaces
{
    public interface IPetListingService
    {
        Task<List<PetListingDto>> GetPetListingsAsync(CancellationToken cancellationToken);
        Task<PetListingDto> GetPetListingByIdAsync(int petListingId, CancellationToken cancellationToken);
        Task<List<PetListingDto>> GetPetListingsByPetIdAsync(int petId, CancellationToken cancellationToken);
        Task<List<PetListingDto>> GetPetListingsByUserIdAsync(int userId, CancellationToken cancellationToken);
        Task<PetListingDto> CreatePetListingAsync(UpsertPetListingDto petListing, CancellationToken cancellationToken);
        Task<PetListingDto> UpdatePetListingAsync(UpsertPetListingDto petListing, CancellationToken cancellationToken);
        Task<bool> ResolvePetListingAsync(int petListingId, CancellationToken cancellationToken);
        Task<bool> ClosePetListingAsync(int petListingId, CancellationToken cancellationToken);
        Task<bool> DeactivatePetListingAsync(int petListingId, CancellationToken cancellationToken);
    }
}
