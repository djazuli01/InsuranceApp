namespace InsuranceApp.Application.Auth.DTOs;

/// <summary>
/// Response returned after successful login containing JWT access and opaque refresh tokens.
/// </summary>
/// <param name="AccessToken">Signed JWT access token to include in the Authorization: Bearer header.</param>
/// <param name="RefreshToken">Opaque refresh token for obtaining new access tokens.</param>
/// <param name="ExpiresAt">UTC ISO 8601 expiry timestamp of the access token.</param>
public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset ExpiresAt);
