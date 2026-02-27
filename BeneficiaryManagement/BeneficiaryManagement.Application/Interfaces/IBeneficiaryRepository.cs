using BeneficiaryManagement.Domain.Entities;

namespace BeneficiaryManagement.Application.Interfaces;

public interface IBeneficiaryRepository
{
    Task<Beneficiary?> GetByIdAsync(int id);
    Task<Beneficiary?> GetByNationalIdAsync(string nationalId);
    Task<(IEnumerable<Beneficiary> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize);
    Task AddAsync(Beneficiary beneficiary);
    Task UpdateAsync(Beneficiary beneficiary);
    Task DeleteAsync(Beneficiary beneficiary);
    Task<bool> ExistsAsync(string nationalId, int? excludeId = null);
}
