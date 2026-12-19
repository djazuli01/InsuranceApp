using InsuranceApp.Application.Common.Exceptions;
using InsuranceApp.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace InsuranceApp.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;

    public UnitOfWork(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
               {
                   SqlState: PostgresErrorCodes.UniqueViolation
               })
        {
            throw new DuplicateResourceException("A record with the same unique value already exists.", ex);
        }
    }
}
