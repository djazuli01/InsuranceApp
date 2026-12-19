using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Application.Applications.DTOs;

/// <summary>
/// Represents an insurance application record.
/// </summary>
public sealed record ApplicationResponse(
    Guid Id,
    string ApplicationNumber,
    string CustomerName,
    string ProductCode,
    decimal Premium,
    ApplicationStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
