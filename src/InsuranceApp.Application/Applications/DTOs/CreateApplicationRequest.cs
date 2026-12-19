namespace InsuranceApp.Application.Applications.DTOs;

/// <summary>
/// Request payload to create a new insurance application. Status is always initialized to Submitted.
/// </summary>
public sealed record CreateApplicationRequest(
    string? ApplicationNumber,
    string? CustomerName,
    string? ProductCode,
    decimal? Premium);
