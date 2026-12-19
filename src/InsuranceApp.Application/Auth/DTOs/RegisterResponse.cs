namespace InsuranceApp.Application.Auth.DTOs;

/// <summary>
/// Response returned after successful user registration. Does not contain credentials or tokens.
/// </summary>
/// <param name="Id">Unique identifier of the newly created user.</param>
/// <param name="Username">The registered username.</param>
public sealed record RegisterResponse(Guid Id, string Username);
