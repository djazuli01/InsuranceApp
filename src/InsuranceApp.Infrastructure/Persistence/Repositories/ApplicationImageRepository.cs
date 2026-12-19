using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Images.DTOs;
using InsuranceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Infrastructure.Persistence.Repositories;

public sealed class ApplicationImageRepository : IApplicationImageRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ApplicationImageRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ApplicationImageResponse>> GetMetadataByApplicationIdAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        // Project metadata only so EF Core never loads BYTEA image payloads during list queries.
        return await _dbContext.ApplicationImages
            .AsNoTracking()
            .Where(i => i.ApplicationId == applicationId)
            .OrderBy(i => i.CreatedAt)
            .ThenBy(i => i.Id)
            .Select(i => new ApplicationImageResponse(
                i.Id,
                i.ApplicationId,
                i.FileName,
                i.ContentType,
                i.FileSize,
                i.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public Task<ApplicationImage?> GetByIdAsync(Guid imageId, CancellationToken cancellationToken = default)
    {
        return _dbContext.ApplicationImages
            .FirstOrDefaultAsync(i => i.Id == imageId, cancellationToken);
    }

    public Task<ApplicationImage?> GetByIdAsNoTrackingAsync(Guid imageId, CancellationToken cancellationToken = default)
    {
        return _dbContext.ApplicationImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == imageId, cancellationToken);
    }

    public async Task AddAsync(ApplicationImage image, CancellationToken cancellationToken = default)
    {
        await _dbContext.ApplicationImages.AddAsync(image, cancellationToken);
    }

    public void Remove(ApplicationImage image)
    {
        _dbContext.ApplicationImages.Remove(image);
    }
}
