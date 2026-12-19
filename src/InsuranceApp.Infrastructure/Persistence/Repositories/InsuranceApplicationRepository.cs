using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Infrastructure.Persistence.Repositories;

public sealed class InsuranceApplicationRepository : IApplicationRepository
{
    private readonly ApplicationDbContext _dbContext;

    public InsuranceApplicationRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<InsuranceApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.InsuranceApplications
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public Task<InsuranceApplication?> GetByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.InsuranceApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByApplicationNumberAsync(
        string applicationNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.InsuranceApplications
            .AsNoTracking()
            .Where(a => a.ApplicationNumber == applicationNumber);

        if (excludeId.HasValue)
        {
            query = query.Where(a => a.Id != excludeId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<InsuranceApplication> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        ApplicationStatus? status,
        bool sortAscending,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.InsuranceApplications.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        if (totalCount == 0)
        {
            return ([], 0);
        }

        // Secondary sort by Id ensures deterministic pagination with no duplicate/skipped rows.
        query = sortAscending
            ? query.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            : query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(InsuranceApplication application, CancellationToken cancellationToken = default)
    {
        await _dbContext.InsuranceApplications.AddAsync(application, cancellationToken);
    }

    public void Remove(InsuranceApplication application)
    {
        _dbContext.InsuranceApplications.Remove(application);
    }
}
