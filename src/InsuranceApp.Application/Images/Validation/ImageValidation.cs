namespace InsuranceApp.Application.Images.Validation;

public static class ImageValidation
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    public const int MaxFileNameLength = 255;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png"
    };

    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public static bool HasAllowedExtension(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return false;
        }

        var extension = Path.GetExtension(fileName);
        return AllowedExtensions.Contains(extension);
    }

    /// <summary>
    /// Detects JPG or PNG format by inspecting the file's magic bytes.
    /// Returns the canonical MIME content type, or null if unsupported.
    /// </summary>
    public static string? DetectContentTypeByMagicBytes(ReadOnlySpan<byte> fileBytes)
    {
        if (fileBytes.Length >= JpegSignature.Length &&
            fileBytes[..JpegSignature.Length].SequenceEqual(JpegSignature))
        {
            return "image/jpeg";
        }

        if (fileBytes.Length >= PngSignature.Length &&
            fileBytes[..PngSignature.Length].SequenceEqual(PngSignature))
        {
            return "image/png";
        }

        return null;
    }

    public static string SanitizeFileName(string? rawFileName)
    {
        var baseName = Path.GetFileName(rawFileName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(baseName))
        {
            return "image";
        }

        if (baseName.Length <= MaxFileNameLength)
        {
            return baseName;
        }

        var extension = Path.GetExtension(baseName);
        var maxStemLength = Math.Max(1, MaxFileNameLength - extension.Length);
        return string.Concat(baseName.AsSpan(0, maxStemLength), extension);
    }
}
