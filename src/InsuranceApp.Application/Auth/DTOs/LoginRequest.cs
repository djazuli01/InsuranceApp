namespace InsuranceApp.Application.Auth.DTOs;

/// <summary>
/// Request payload to authenticate a user and receive access and refresh tokens.
/// </summary>
/// <param name="Username">Registered username.</param>
/// <param name="Password">Account password.</param>
public sealed record LoginRequest(string? Username, string? Password);
