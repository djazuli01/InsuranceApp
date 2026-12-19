using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Domain.Entities;

public class InsuranceApplication
{
    public Guid Id { get; set; }
    public string ApplicationNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public decimal Premium { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<ApplicationImage> Images { get; set; } = new List<ApplicationImage>();
}
