using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Application.Applications.Validation;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Common.Exceptions;
using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Application.Applications.Services;

public sealed class InsuranceApplicationService : IInsuranceApplicationService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public InsuranceApplicationService(
        IApplicationRepository applicationRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<ApplicationResponse>> CreateAsync(
        CreateApplicationRequest? request,
        CancellationToken cancellationToken = default)
    {
        var errors = ApplicationValidation.ValidateCreate(request);
        if (errors.Count > 0)
        {
            return Result<ApplicationResponse>.ValidationFailure(errors);
        }

        var applicationNumber = request!.ApplicationNumber!.Trim();
        var customerName = request.CustomerName!.Trim();
        var productCode = request.ProductCode!.Trim();
        var premium = request.Premium!.Value;

        if (await _applicationRepository.ExistsByApplicationNumberAsync(applicationNumber, cancellationToken: cancellationToken))
        {
            return Result<ApplicationResponse>.Conflict(
                $"An application with number '{applicationNumber}' already exists.");
        }

        var now = _dateTimeProvider.UtcNow;
        var entity = new InsuranceApplication
        {
            Id = Guid.NewGuid(),
            ApplicationNumber = applicationNumber,
            CustomerName = customerName,
            ProductCode = productCode,
            Premium = premium,
            Status = ApplicationStatus.Submitted,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _applicationRepository.AddAsync(entity, cancellationToken);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateResourceException)
        {
            return Result<ApplicationResponse>.Conflict(
                $"An application with number '{applicationNumber}' already exists.");
        }

        return Result<ApplicationResponse>.Success(MapToResponse(entity));
    }

    public async Task<Result<PagedResponse<ApplicationResponse>>> GetPagedAsync(
        ApplicationQueryParameters? parameters,
        CancellationToken cancellationToken = default)
    {
        var (errors, query) = ApplicationValidation.ValidateQuery(parameters);
        if (errors.Count > 0 || query is null)
        {
            return Result<PagedResponse<ApplicationResponse>>.ValidationFailure(errors);
        }

        var (items, totalCount) = await _applicationRepository.GetPagedAsync(
            query.Page,
            query.PageSize,
            query.Status,
            query.SortAscending,
            cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling((double)totalCount / query.PageSize);

        var data = items.Select(MapToResponse).ToList();

        return Result<PagedResponse<ApplicationResponse>>.Success(
            new PagedResponse<ApplicationResponse>(data, query.Page, query.PageSize, totalCount, totalPages));
    }

    public async Task<Result<ApplicationResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _applicationRepository.GetByIdAsNoTrackingAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<ApplicationResponse>.NotFound($"Application with ID '{id}' was not found.");
        }

        return Result<ApplicationResponse>.Success(MapToResponse(entity));
    }

    public async Task<Result<ApplicationResponse>> UpdateAsync(
        Guid id,
        UpdateApplicationRequest? request,
        CancellationToken cancellationToken = default)
    {
        var entity = await _applicationRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<ApplicationResponse>.NotFound($"Application with ID '{id}' was not found.");
        }

        var (errors, parsedStatus) = ApplicationValidation.ValidateUpdate(request);
        if (errors.Count > 0)
        {
            return Result<ApplicationResponse>.ValidationFailure(errors);
        }

        var applicationNumber = request!.ApplicationNumber!.Trim();

        if (!string.Equals(entity.ApplicationNumber, applicationNumber, StringComparison.Ordinal) &&
            await _applicationRepository.ExistsByApplicationNumberAsync(applicationNumber, excludeId: id, cancellationToken))
        {
            return Result<ApplicationResponse>.Conflict(
                $"An application with number '{applicationNumber}' already exists.");
        }

        entity.ApplicationNumber = applicationNumber;
        entity.CustomerName = request.CustomerName!.Trim();
        entity.ProductCode = request.ProductCode!.Trim();
        entity.Premium = request.Premium!.Value;

        // Any valid status may transition to any other valid status (no transition restrictions).
        if (parsedStatus.HasValue)
        {
            entity.Status = parsedStatus.Value;
        }

        entity.UpdatedAt = _dateTimeProvider.UtcNow;

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateResourceException)
        {
            return Result<ApplicationResponse>.Conflict(
                $"An application with number '{applicationNumber}' already exists.");
        }

        return Result<ApplicationResponse>.Success(MapToResponse(entity));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _applicationRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<bool>.NotFound($"Application with ID '{id}' was not found.");
        }

        _applicationRepository.Remove(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static ApplicationResponse MapToResponse(InsuranceApplication entity) =>
        new(
            entity.Id,
            entity.ApplicationNumber,
            entity.CustomerName,
            entity.ProductCode,
            entity.Premium,
            entity.Status,
            entity.CreatedAt,
            entity.UpdatedAt);
}
