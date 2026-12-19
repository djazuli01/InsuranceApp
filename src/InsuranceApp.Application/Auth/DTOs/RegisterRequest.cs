namespace InsuranceApp.Application.Auth.DTOs;

/// <summary>
/// Request payload to register a new user account.
/// </summary>
/// <param name="Username">3 to 50 characters: letters, digits, dot, underscore, or hyphen.</param>
/// <param name="Password">8 to 128 characters containing at least one letter and one digit.</param>
public sealed record RegisterRequest(string? Username, string? Password);
