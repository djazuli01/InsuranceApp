namespace InsuranceApp.Domain.Entities;

public class ApplicationImage
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public byte[] ImageData { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }

    public InsuranceApplication Application { get; set; } = null!;
}
