using InsuranceApp.Application.Common.Interfaces;

namespace InsuranceApp.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
