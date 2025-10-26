using WanderPaws.Application.DTOs;

namespace WanderPaws.Application.Interfaces
{
    public interface IPetService
    {
        Task<List<PetDto>> GetPetsByOwnerAsync(int ownerId, CancellationToken cancellationToken);
        Task<PetDto> GetPetByIdAsync(int petId, CancellationToken cancellationToken);
        Task<PetDto> GetPetByQrCodeAsync(string petQrCodeId, CancellationToken cancellationToken);
        Task<PetDto> CreatePetAsync(UpsertPetDto pet, CancellationToken cancellationToken);
        Task<PetDto> UpdatePetAsync(UpsertPetDto pet, CancellationToken cancellationToken);
        Task<bool> DeactivatePetAsync(int petId, CancellationToken cancellationToken);
    }
}
