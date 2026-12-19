namespace InsuranceApp.Application.Auth.DTOs;

/// <summary>
/// Request payload to revoke a refresh token and log out the session.
/// </summary>
/// <param name="RefreshToken">The opaque refresh token to revoke.</param>
public sealed record LogoutRequest(string? RefreshToken);
