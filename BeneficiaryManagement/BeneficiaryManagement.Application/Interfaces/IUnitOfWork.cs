namespace BeneficiaryManagement.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBeneficiaryRepository Beneficiaries { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
