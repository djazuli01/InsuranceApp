using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Application.Common.Interfaces;

public interface IApplicationRepository
{
    Task<InsuranceApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<InsuranceApplication?> GetByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByApplicationNumberAsync(
        string applicationNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<InsuranceApplication> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        ApplicationStatus? status,
        bool sortAscending,
        CancellationToken cancellationToken = default);
    Task AddAsync(InsuranceApplication application, CancellationToken cancellationToken = default);
    void Remove(InsuranceApplication application);
}
