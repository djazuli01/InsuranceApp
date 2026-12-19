using InsuranceApp.Application.Dashboard.DTOs;
using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Application.Common.Interfaces;

public interface IDashboardRepository
{
    Task<IReadOnlyDictionary<ApplicationStatus, int>> GetStatusCountsAsync(
        CancellationToken cancellationToken = default);
}
