using InsuranceApp.Application.Common;
using InsuranceApp.Application.Images.DTOs;

namespace InsuranceApp.Application.Images.Services;

public interface IApplicationImageService
{
    Task<Result<ApplicationImageResponse>> UploadAsync(
        Guid applicationId,
        string? fileName,
        long fileLength,
        byte[]? data,
        CancellationToken cancellationToken = default);

    Task<Result<ListResponse<ApplicationImageResponse>>> GetByApplicationIdAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default);

    Task<Result<ApplicationImageContent>> GetContentAsync(
        Guid imageId,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(
        Guid imageId,
        CancellationToken cancellationToken = default);
}
