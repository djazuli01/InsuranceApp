namespace InsuranceApp.Application.Applications.DTOs;

/// <summary>
/// Query parameters for paginated, filtered, and sorted application listings.
/// </summary>
public sealed class ApplicationQueryParameters
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
    public const string DefaultSort = "createdAt desc";

    public int Page { get; set; } = DefaultPage;
    public int PageSize { get; set; } = DefaultPageSize;
    public string? Status { get; set; }
    public string? Sort { get; set; } = DefaultSort;
}
