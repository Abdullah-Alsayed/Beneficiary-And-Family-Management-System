using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace BeneficiaryManagement.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    private IBeneficiaryRepository? _beneficiaries;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IBeneficiaryRepository Beneficiaries => _beneficiaries ??= new Repositories.BeneficiaryRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null) return;

        try
        {
            await _transaction.CommitAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction == null) return;

        try
        {
            await _transaction.RollbackAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
    }
}
