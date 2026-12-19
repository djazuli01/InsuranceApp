namespace InsuranceApp.Application.Auth.DTOs;

/// <summary>
/// Request payload to rotate a refresh token and obtain a new access/refresh token pair.
/// </summary>
/// <param name="RefreshToken">The opaque refresh token issued at login or previous refresh.</param>
public sealed record RefreshTokenRequest(string? RefreshToken);
