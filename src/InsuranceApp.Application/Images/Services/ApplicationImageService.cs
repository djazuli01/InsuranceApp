using InsuranceApp.Application.Common;
using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Images.DTOs;
using InsuranceApp.Application.Images.Validation;
using InsuranceApp.Domain.Entities;

namespace InsuranceApp.Application.Images.Services;

public sealed class ApplicationImageService : IApplicationImageService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IApplicationImageRepository _imageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ApplicationImageService(
        IApplicationRepository applicationRepository,
        IApplicationImageRepository imageRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _applicationRepository = applicationRepository;
        _imageRepository = imageRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<ApplicationImageResponse>> UploadAsync(
        Guid applicationId,
        string? fileName,
        long fileLength,
        byte[]? data,
        CancellationToken cancellationToken = default)
    {
        var application = await _applicationRepository.GetByIdAsNoTrackingAsync(applicationId, cancellationToken);
        if (application is null)
        {
            return Result<ApplicationImageResponse>.NotFound(
                $"Application with ID '{applicationId}' was not found.");
        }

        if (fileLength > ImageValidation.MaxFileSizeBytes)
        {
            return Result<ApplicationImageResponse>.PayloadTooLarge(
                "Image file size must not exceed 5 MB.");
        }

        if (fileLength <= 0 || data is null || data.Length == 0)
        {
            return Result<ApplicationImageResponse>.ValidationFailure(
                new Dictionary<string, string[]> { ["file"] = ["A non-empty image file is required."] });
        }

        if (data.Length > ImageValidation.MaxFileSizeBytes)
        {
            return Result<ApplicationImageResponse>.PayloadTooLarge(
                "Image file size must not exceed 5 MB.");
        }

        if (!ImageValidation.HasAllowedExtension(fileName))
        {
            return Result<ApplicationImageResponse>.ValidationFailure(
                new Dictionary<string, string[]>
                {
                    ["file"] = ["Only JPG, JPEG, and PNG image files are supported."]
                });
        }

        var detectedContentType = ImageValidation.DetectContentTypeByMagicBytes(data);
        if (detectedContentType is null)
        {
            return Result<ApplicationImageResponse>.ValidationFailure(
                new Dictionary<string, string[]>
                {
                    ["file"] = ["Invalid image content. Only valid JPG, JPEG, and PNG files are supported."]
                });
        }

        var sanitizedFileName = ImageValidation.SanitizeFileName(fileName);

        var image = new ApplicationImage
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            FileName = sanitizedFileName,
            ContentType = detectedContentType,
            FileSize = data.LongLength,
            ImageData = data,
            CreatedAt = _dateTimeProvider.UtcNow
        };

        await _imageRepository.AddAsync(image, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ApplicationImageResponse>.Success(
            new ApplicationImageResponse(
                image.Id,
                image.ApplicationId,
                image.FileName,
                image.ContentType,
                image.FileSize,
                image.CreatedAt));
    }

    public async Task<Result<ListResponse<ApplicationImageResponse>>> GetByApplicationIdAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        var application = await _applicationRepository.GetByIdAsNoTrackingAsync(applicationId, cancellationToken);
        if (application is null)
        {
            return Result<ListResponse<ApplicationImageResponse>>.NotFound(
                $"Application with ID '{applicationId}' was not found.");
        }

        var metadata = await _imageRepository.GetMetadataByApplicationIdAsync(applicationId, cancellationToken);
        return Result<ListResponse<ApplicationImageResponse>>.Success(
            new ListResponse<ApplicationImageResponse>(metadata));
    }

    public async Task<Result<ApplicationImageContent>> GetContentAsync(
        Guid imageId,
        CancellationToken cancellationToken = default)
    {
        var image = await _imageRepository.GetByIdAsNoTrackingAsync(imageId, cancellationToken);
        if (image is null)
        {
            return Result<ApplicationImageContent>.NotFound($"Image with ID '{imageId}' was not found.");
        }

        return Result<ApplicationImageContent>.Success(
            new ApplicationImageContent(image.FileName, image.ContentType, image.ImageData));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid imageId,
        CancellationToken cancellationToken = default)
    {
        var image = await _imageRepository.GetByIdAsync(imageId, cancellationToken);
        if (image is null)
        {
            return Result<bool>.NotFound($"Image with ID '{imageId}' was not found.");
        }

        _imageRepository.Remove(image);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
