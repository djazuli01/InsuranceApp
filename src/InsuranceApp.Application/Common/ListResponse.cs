namespace InsuranceApp.Application.Common;

/// <summary>
/// Standard response wrapper for non-paginated list endpoints.
/// </summary>
public sealed record ListResponse<T>(IReadOnlyList<T> Data);
