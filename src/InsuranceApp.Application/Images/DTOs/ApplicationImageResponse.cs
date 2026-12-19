namespace InsuranceApp.Application.Images.DTOs;

/// <summary>
/// Metadata for an image attached to an insurance application (excludes raw binary data).
/// </summary>
public sealed record ApplicationImageResponse(
    Guid Id,
    Guid ApplicationId,
    string FileName,
    string ContentType,
    long FileSize,
    DateTimeOffset CreatedAt);
