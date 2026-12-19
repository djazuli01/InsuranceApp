using InsuranceApp.Application.Auth.DTOs;
using InsuranceApp.Application.Common;

namespace InsuranceApp.Application.Auth.Services;

public interface IAuthService
{
    Task<Result<RegisterResponse>> RegisterAsync(
        RegisterRequest? request,
        CancellationToken cancellationToken = default);

    Task<Result<LoginResponse>> LoginAsync(
        LoginRequest? request,
        CancellationToken cancellationToken = default);
}
