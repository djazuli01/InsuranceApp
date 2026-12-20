using InsuranceApp.Application.Common;
using InsuranceApp.Application.Images.Services;
using InsuranceApp.Application.Images.Validation;
using InsuranceApp.Domain.Entities;
using InsuranceApp.UnitTests.Fakes;

namespace InsuranceApp.UnitTests;

public class ApplicationImageServiceTests
{
    private static readonly byte[] ValidJpegBytes = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];
    private static readonly byte[] ValidPngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00];
    private static readonly byte[] PdfBytes = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37]; // %PDF-1.7

    private readonly FakeDateTimeProvider _clock = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly InMemoryApplicationRepository _applicationRepository = new();
    private readonly InMemoryApplicationImageRepository _imageRepository = new();
    private readonly ApplicationImageService _sut;
    private readonly Guid _existingAppId;

    public ApplicationImageServiceTests()
    {
        _existingAppId = Guid.NewGuid();
        _applicationRepository.Applications.Add(new InsuranceApplication
        {
            Id = _existingAppId,
            ApplicationNumber = "APP-IMG-1",
            CustomerName = "Image Owner",
            ProductCode = "LIFE-01",
            Premium = 500m,
            CreatedAt = _clock.UtcNow,
            UpdatedAt = _clock.UtcNow
        });

        _sut = new ApplicationImageService(
            _applicationRepository,
            _imageRepository,
            _unitOfWork,
            _clock);
    }

    [Theory]
    [InlineData("photo.jpg", "image/jpeg")]
    [InlineData("scan.jpeg", "image/jpeg")]
    public async Task Upload_WithValidJpeg_StoresImageAndReturnsMetadata(string fileName, string expectedMime)
    {
        var result = await _sut.UploadAsync(_existingAppId, fileName, ValidJpegBytes.Length, ValidJpegBytes);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedMime, result.Value!.ContentType);
        Assert.Equal(ValidJpegBytes.Length, result.Value.FileSize);
        Assert.Equal(_existingAppId, result.Value.ApplicationId);
        Assert.Single(_imageRepository.Images);
    }

    [Fact]
    public async Task Upload_WithValidPng_StoresImageAndSanitizesPathTraversalFilename()
    {
        var result = await _sut.UploadAsync(
            _existingAppId,
            @"..\..\secret\id-card.png",
            ValidPngBytes.Length,
            ValidPngBytes);

        Assert.True(result.IsSuccess);
        Assert.Equal("image/png", result.Value!.ContentType);
        Assert.Equal("id-card.png", result.Value.FileName);
    }

    [Fact]
    public async Task Upload_WithPdfOrSpoofedJpgExtension_ReturnsValidationFailure()
    {
        var pdfResult = await _sut.UploadAsync(_existingAppId, "document.pdf", PdfBytes.Length, PdfBytes);
        var spoofedResult = await _sut.UploadAsync(_existingAppId, "fake.jpg", PdfBytes.Length, PdfBytes);

        Assert.Equal(ErrorType.Validation, pdfResult.ErrorType);
        Assert.Equal(ErrorType.Validation, spoofedResult.ErrorType);
        Assert.Empty(_imageRepository.Images);
    }

    [Fact]
    public async Task Upload_ExceedingFiveMegabytes_ReturnsPayloadTooLarge()
    {
        var oversizedLength = ImageValidation.MaxFileSizeBytes + 1;

        var result = await _sut.UploadAsync(_existingAppId, "huge.jpg", oversizedLength, null);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.PayloadTooLarge, result.ErrorType);
        Assert.Empty(_imageRepository.Images);
    }

    [Fact]
    public async Task Upload_ToNonexistentApplication_ReturnsNotFound()
    {
        var result = await _sut.UploadAsync(Guid.NewGuid(), "photo.jpg", ValidJpegBytes.Length, ValidJpegBytes);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task Upload_EmptyFile_ReturnsValidationFailure()
    {
        var result = await _sut.UploadAsync(_existingAppId, "empty.jpg", 0, []);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task ListRetrieveAndDelete_WorkAsExpectedAndHandleMissingIds()
    {
        var uploaded = await _sut.UploadAsync(_existingAppId, "doc.png", ValidPngBytes.Length, ValidPngBytes);

        var list = await _sut.GetByApplicationIdAsync(_existingAppId);
        Assert.True(list.IsSuccess);
        Assert.Single(list.Value!.Data);

        var content = await _sut.GetContentAsync(uploaded.Value!.Id);
        Assert.True(content.IsSuccess);
        Assert.Equal("image/png", content.Value!.ContentType);
        Assert.Equal(ValidPngBytes, content.Value.Data);

        var deleted = await _sut.DeleteAsync(uploaded.Value.Id);
        Assert.True(deleted.IsSuccess);

        var missingContent = await _sut.GetContentAsync(uploaded.Value.Id);
        var missingDelete = await _sut.DeleteAsync(uploaded.Value.Id);
        var missingAppList = await _sut.GetByApplicationIdAsync(Guid.NewGuid());

        Assert.Equal(ErrorType.NotFound, missingContent.ErrorType);
        Assert.Equal(ErrorType.NotFound, missingDelete.ErrorType);
        Assert.Equal(ErrorType.NotFound, missingAppList.ErrorType);
    }
}
