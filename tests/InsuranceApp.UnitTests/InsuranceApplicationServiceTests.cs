using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Application.Applications.Services;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Common.Exceptions;
using InsuranceApp.Domain.Enums;
using InsuranceApp.UnitTests.Fakes;

namespace InsuranceApp.UnitTests;

public class InsuranceApplicationServiceTests
{
    private readonly FakeDateTimeProvider _clock = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly InMemoryApplicationRepository _repository = new();
    private readonly InsuranceApplicationService _sut;

    public InsuranceApplicationServiceTests()
    {
        _sut = new InsuranceApplicationService(_repository, _unitOfWork, _clock);
    }

    [Fact]
    public async Task Create_WithValidData_GeneratesIdAndForcesSubmittedStatus()
    {
        var result = await _sut.CreateAsync(new CreateApplicationRequest(
            "  APP-0001  ",
            "  Budi Santoso  ",
            "LIFE-01",
            1200.50m));

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value!.Id);
        Assert.Equal("APP-0001", result.Value.ApplicationNumber);
        Assert.Equal("Budi Santoso", result.Value.CustomerName);
        Assert.Equal(ApplicationStatus.Submitted, result.Value.Status);
        Assert.Equal(_clock.UtcNow, result.Value.CreatedAt);
        Assert.Equal(_clock.UtcNow, result.Value.UpdatedAt);
    }

    [Theory]
    [InlineData("", "Budi", "LIFE-01", 100, "applicationNumber")]
    [InlineData("APP-1", "", "LIFE-01", 100, "customerName")]
    [InlineData("APP-1", "Budi", "", 100, "productCode")]
    [InlineData("APP-1", "Budi", "LIFE-01", 0, "premium")]
    [InlineData("APP-1", "Budi", "LIFE-01", -50.25, "premium")]
    [InlineData("APP-1", "Budi", "LIFE-01", 10.123, "premium")]
    public async Task Create_WithInvalidData_ReturnsValidationFailure(
        string appNumber,
        string customerName,
        string productCode,
        decimal premium,
        string expectedField)
    {
        var result = await _sut.CreateAsync(new CreateApplicationRequest(
            appNumber, customerName, productCode, premium));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
        Assert.Contains(expectedField, result.ValidationErrors!.Keys);
        Assert.Empty(_repository.Applications);
    }

    [Fact]
    public async Task Create_WithDuplicateApplicationNumber_ReturnsConflict()
    {
        await _sut.CreateAsync(new CreateApplicationRequest("APP-DUP", "First", "LIFE-01", 500m));

        var duplicate = await _sut.CreateAsync(new CreateApplicationRequest("APP-DUP", "Second", "HEALTH-01", 700m));

        Assert.False(duplicate.IsSuccess);
        Assert.Equal(ErrorType.Conflict, duplicate.ErrorType);
        Assert.Single(_repository.Applications);
        Assert.Equal("First", _repository.Applications[0].CustomerName);
    }

    [Fact]
    public async Task Create_WhenRaceConditionThrowsDuplicate_ReturnsConflict()
    {
        _unitOfWork.ExceptionToThrow = new DuplicateResourceException("Unique violation");

        var result = await _sut.CreateAsync(new CreateApplicationRequest("APP-RACE", "Name", "LIFE-01", 100m));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task GetById_ReturnsExistingOrNotFound()
    {
        var created = await _sut.CreateAsync(new CreateApplicationRequest("APP-0010", "Siti", "HEALTH-02", 850m));

        var found = await _sut.GetByIdAsync(created.Value!.Id);
        var missing = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.True(found.IsSuccess);
        Assert.Equal("APP-0010", found.Value!.ApplicationNumber);
        Assert.False(missing.IsSuccess);
        Assert.Equal(ErrorType.NotFound, missing.ErrorType);
    }

    [Fact]
    public async Task Update_AllowsAnyValidStatusTransitionAndSameApplicationNumber()
    {
        var created = await _sut.CreateAsync(new CreateApplicationRequest("APP-0100", "Andi", "AUTO-01", 1000m));
        _clock.Advance(TimeSpan.FromHours(2));

        var approved = await _sut.UpdateAsync(
            created.Value!.Id,
            new UpdateApplicationRequest("APP-0100", "Andi Updated", "AUTO-02", 1500.75m, "Approved"));

        Assert.True(approved.IsSuccess);
        Assert.Equal(ApplicationStatus.Approved, approved.Value!.Status);
        Assert.Equal("Andi Updated", approved.Value.CustomerName);
        Assert.Equal(_clock.UtcNow, approved.Value.UpdatedAt);

        // Project decision: any valid status may change to any other valid status.
        var reverted = await _sut.UpdateAsync(
            created.Value.Id,
            new UpdateApplicationRequest("APP-0100", "Andi Updated", "AUTO-02", 1500.75m, "Submitted"));

        Assert.True(reverted.IsSuccess);
        Assert.Equal(ApplicationStatus.Submitted, reverted.Value!.Status);
    }

    [Fact]
    public async Task Update_WithInvalidStatusOrDuplicateNumberOrMissingId_ReturnsExpectedError()
    {
        var first = await _sut.CreateAsync(new CreateApplicationRequest("APP-1", "One", "LIFE-01", 100m));
        var second = await _sut.CreateAsync(new CreateApplicationRequest("APP-2", "Two", "LIFE-01", 200m));

        var invalidStatus = await _sut.UpdateAsync(
            first.Value!.Id,
            new UpdateApplicationRequest("APP-1", "One", "LIFE-01", 100m, "Pending"));
        Assert.Equal(ErrorType.Validation, invalidStatus.ErrorType);
        Assert.Contains("status", invalidStatus.ValidationErrors!.Keys);

        var numericStatus = await _sut.UpdateAsync(
            first.Value.Id,
            new UpdateApplicationRequest("APP-1", "One", "LIFE-01", 100m, "0"));
        Assert.Equal(ErrorType.Validation, numericStatus.ErrorType);

        var duplicateNumber = await _sut.UpdateAsync(
            second.Value!.Id,
            new UpdateApplicationRequest("APP-1", "Two", "LIFE-01", 200m, "Underwriting"));
        Assert.Equal(ErrorType.Conflict, duplicateNumber.ErrorType);

        var notFound = await _sut.UpdateAsync(
            Guid.NewGuid(),
            new UpdateApplicationRequest("APP-X", "Ghost", "LIFE-01", 100m, "Approved"));
        Assert.Equal(ErrorType.NotFound, notFound.ErrorType);
    }

    [Fact]
    public async Task Delete_RemovesExistingOrReturnsNotFound()
    {
        var created = await _sut.CreateAsync(new CreateApplicationRequest("APP-DEL", "Delete Me", "LIFE-01", 300m));

        var deleted = await _sut.DeleteAsync(created.Value!.Id);
        var deleteAgain = await _sut.DeleteAsync(created.Value.Id);

        Assert.True(deleted.IsSuccess);
        Assert.False(deleteAgain.IsSuccess);
        Assert.Equal(ErrorType.NotFound, deleteAgain.ErrorType);
    }

    [Fact]
    public async Task GetPaged_PaginatesFiltersAndSortsAcross25Records()
    {
        for (var i = 1; i <= 25; i++)
        {
            _clock.Advance(TimeSpan.FromHours(1));
            var created = await _sut.CreateAsync(
                new CreateApplicationRequest($"APP-{i:D4}", $"Customer {i}", "LIFE-01", 100m + i));

            if (i <= 5)
            {
                await _sut.UpdateAsync(
                    created.Value!.Id,
                    new UpdateApplicationRequest($"APP-{i:D4}", $"Customer {i}", "LIFE-01", 100m + i, "Approved"));
            }
        }

        var page1 = await _sut.GetPagedAsync(new ApplicationQueryParameters { Page = 1, PageSize = 10 });
        var page2 = await _sut.GetPagedAsync(new ApplicationQueryParameters { Page = 2, PageSize = 10 });
        var page3 = await _sut.GetPagedAsync(new ApplicationQueryParameters { Page = 3, PageSize = 10 });

        Assert.Equal(25, page1.Value!.TotalCount);
        Assert.Equal(3, page1.Value.TotalPages);
        Assert.Equal(10, page1.Value.Data.Count);
        Assert.Equal("APP-0025", page1.Value.Data[0].ApplicationNumber); // default desc
        Assert.Equal(10, page2.Value!.Data.Count);
        Assert.Equal(5, page3.Value!.Data.Count);

        var page1Ids = page1.Value.Data.Select(x => x.Id).ToHashSet();
        Assert.DoesNotContain(page2.Value.Data, x => page1Ids.Contains(x.Id));

        var filtered = await _sut.GetPagedAsync(new ApplicationQueryParameters
        {
            Page = 1,
            PageSize = 10,
            Status = "Approved",
            Sort = "createdAt asc"
        });

        Assert.Equal(5, filtered.Value!.TotalCount);
        Assert.All(filtered.Value.Data, a => Assert.Equal(ApplicationStatus.Approved, a.Status));
        Assert.Equal("APP-0001", filtered.Value.Data[0].ApplicationNumber);
    }

    [Fact]
    public async Task GetPaged_WhenEmpty_ReturnsEmptyDataAndZeroTotals()
    {
        var result = await _sut.GetPagedAsync(new ApplicationQueryParameters());

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value!.Data);
        Assert.Equal(0, result.Value.TotalCount);
        Assert.Equal(0, result.Value.TotalPages);
    }

    [Theory]
    [InlineData(0, 10, null, "createdAt desc", "page")]
    [InlineData(1, 0, null, "createdAt desc", "pageSize")]
    [InlineData(1, 101, null, "createdAt desc", "pageSize")]
    [InlineData(1, 10, "InvalidStatus", "createdAt desc", "status")]
    [InlineData(1, 10, null, "customerName asc", "sort")]
    public async Task GetPaged_WithInvalidQueryParameters_ReturnsValidationFailure(
        int page,
        int pageSize,
        string? status,
        string sort,
        string expectedField)
    {
        var result = await _sut.GetPagedAsync(new ApplicationQueryParameters
        {
            Page = page,
            PageSize = pageSize,
            Status = status,
            Sort = sort
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
        Assert.Contains(expectedField, result.ValidationErrors!.Keys);
    }
}
