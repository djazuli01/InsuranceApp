namespace InsuranceApp.Application.Common;

/// <summary>
/// Standard response wrapper for paginated list endpoints.
/// </summary>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Data,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
