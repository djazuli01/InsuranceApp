namespace InsuranceApp.Application.Images.DTOs;

/// <summary>
/// Binary image content returned when downloading an image.
/// </summary>
public sealed record ApplicationImageContent(
    string FileName,
    string ContentType,
    byte[] Data);
