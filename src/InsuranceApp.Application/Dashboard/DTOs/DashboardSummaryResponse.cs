namespace InsuranceApp.Application.Dashboard.DTOs;

/// <summary>
/// Aggregate counts of insurance applications by status.
/// </summary>
public sealed record DashboardSummaryResponse(
    int TotalApplications,
    int SubmittedCount,
    int UnderwritingCount,
    int ApprovedCount,
    int RejectedCount);
