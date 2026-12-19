using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Application.Common;

namespace InsuranceApp.Application.Applications.Services;

public interface IInsuranceApplicationService
{
    Task<Result<ApplicationResponse>> CreateAsync(
        CreateApplicationRequest? request,
        CancellationToken cancellationToken = default);

    Task<Result<PagedResponse<ApplicationResponse>>> GetPagedAsync(
        ApplicationQueryParameters? parameters,
        CancellationToken cancellationToken = default);

    Task<Result<ApplicationResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result<ApplicationResponse>> UpdateAsync(
        Guid id,
        UpdateApplicationRequest? request,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
