using Darna.Models;

namespace Darna.Services;

public interface IContractService
{
    /// <param name="requesterId">Id du propriétaire qui demande la génération ; null = appel interne du système.</param>
    Task<ServiceResult<int>> GenerateAsync(int reservationId, string? requesterId);

    Task<List<Contract>> GetByUserAsync(string userId);
    Task<Contract?> GetByIdAsync(int id);
    Task<ServiceResult> TerminateAsync(int id, string ownerId);

    byte[] GeneratePdf(Contract contract);
}
