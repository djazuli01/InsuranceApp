using InsuranceApp.Application.Dashboard.DTOs;

namespace InsuranceApp.Application.Dashboard.Services;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default);
}
