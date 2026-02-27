using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Domain.Entities;
using BeneficiaryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BeneficiaryManagement.Infrastructure.Repositories;

public class BeneficiaryRepository : IBeneficiaryRepository
{
    private readonly ApplicationDbContext _context;

    public BeneficiaryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Beneficiary?> GetByIdAsync(int id)
    {
        return await _context.Beneficiaries
            .Include(b => b.FamilyMembers)
            .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
    }

    public async Task<Beneficiary?> GetByNationalIdAsync(string nationalId)
    {
        return await _context.Beneficiaries
            .FirstOrDefaultAsync(b => b.NationalId == nationalId && !b.IsDeleted);
    }

    public async Task<(IEnumerable<Beneficiary> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize)
    {
        var query = _context.Beneficiaries
            .Where(b => !b.IsDeleted)
            .Include(b => b.FamilyMembers)
            .AsNoTracking();

        var totalCount = await query.CountAsync();
        var skip = (pageNumber - 1) * pageSize;
        if (skip < 0) skip = 0;

        var items = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task AddAsync(Beneficiary beneficiary)
    {
        await _context.Beneficiaries.AddAsync(beneficiary);
    }

    public Task UpdateAsync(Beneficiary beneficiary)
    {
        _context.Beneficiaries.Update(beneficiary);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Beneficiary beneficiary)
    {
        beneficiary.IsDeleted = true;
        beneficiary.DeletedAt = DateTime.UtcNow;
        _context.Beneficiaries.Update(beneficiary);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(string nationalId, int? excludeId = null)
    {
        var query = _context.Beneficiaries.AsQueryable();
        if (excludeId.HasValue)
            query = query.Where(b => b.Id != excludeId.Value);

        var result = await query.AnyAsync(b => b.NationalId == nationalId && !b.IsDeleted);
        return result;
    }
}
