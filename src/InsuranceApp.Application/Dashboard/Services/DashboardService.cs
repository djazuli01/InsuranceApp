using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Dashboard.DTOs;
using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Application.Dashboard.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var counts = await _dashboardRepository.GetStatusCountsAsync(cancellationToken);

        var submitted = counts.GetValueOrDefault(ApplicationStatus.Submitted);
        var underwriting = counts.GetValueOrDefault(ApplicationStatus.Underwriting);
        var approved = counts.GetValueOrDefault(ApplicationStatus.Approved);
        var rejected = counts.GetValueOrDefault(ApplicationStatus.Rejected);
        var total = submitted + underwriting + approved + rejected;

        return new DashboardSummaryResponse(
            TotalApplications: total,
            SubmittedCount: submitted,
            UnderwritingCount: underwriting,
            ApprovedCount: approved,
            RejectedCount: rejected);
    }
}
