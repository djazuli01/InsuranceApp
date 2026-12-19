using InsuranceApp.Application.Images.DTOs;
using InsuranceApp.Domain.Entities;

namespace InsuranceApp.Application.Common.Interfaces;

public interface IApplicationImageRepository
{
    Task<IReadOnlyList<ApplicationImageResponse>> GetMetadataByApplicationIdAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default);

    Task<ApplicationImage?> GetByIdAsync(Guid imageId, CancellationToken cancellationToken = default);
    Task<ApplicationImage?> GetByIdAsNoTrackingAsync(Guid imageId, CancellationToken cancellationToken = default);
    Task AddAsync(ApplicationImage image, CancellationToken cancellationToken = default);
    void Remove(ApplicationImage image);
}
