namespace InsuranceApp.Application.Applications.DTOs;

/// <summary>
/// Request payload to update an existing insurance application.
/// Status is optional; if omitted or null, the current status is preserved.
/// </summary>
public sealed record UpdateApplicationRequest(
    string? ApplicationNumber,
    string? CustomerName,
    string? ProductCode,
    decimal? Premium,
    string? Status);
