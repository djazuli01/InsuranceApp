using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Application.Images.DTOs;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Enums;

namespace InsuranceApp.UnitTests.Fakes;

public sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public FakeDateTimeProvider(DateTimeOffset? initialUtcNow = null)
    {
        UtcNow = initialUtcNow ?? new DateTimeOffset(2026, 12, 20, 10, 0, 0, TimeSpan.Zero);
    }

    public DateTimeOffset UtcNow { get; set; }

    public void Advance(TimeSpan delta) => UtcNow = UtcNow.Add(delta);
}

public sealed class FakeUnitOfWork : IUnitOfWork
{
    public Exception? ExceptionToThrow { get; set; }
    public int SaveCalls { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCalls++;
        if (ExceptionToThrow is not null)
        {
            var ex = ExceptionToThrow;
            ExceptionToThrow = null;
            throw ex;
        }

        return Task.FromResult(1);
    }
}

public sealed class FakePasswordHasher : IPasswordHasher
{
    public int DummyVerifyCalls { get; private set; }

    public string Hash(string password) => $"HASHED::{password}";

    public bool Verify(string password, string passwordHash) =>
        passwordHash == $"HASHED::{password}";

    public void VerifyDummy(string password) => DummyVerifyCalls++;
}

public sealed class InMemoryUserRepository : IUserRepository
{
    public List<User> Users { get; } = [];

    public Task<bool> ExistsByNormalizedUsernameAsync(
        string normalizedUsername,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.Any(u => u.NormalizedUsername == normalizedUsername));

    public Task<User?> GetByNormalizedUsernameAsync(
        string normalizedUsername,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.NormalizedUsername == normalizedUsername));

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        Users.Add(user);
        return Task.CompletedTask;
    }
}

public sealed class InMemoryRefreshTokenRepository : IRefreshTokenRepository
{
    public List<RefreshToken> Tokens { get; } = [];

    public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        Tokens.Add(refreshToken);
        return Task.CompletedTask;
    }

    public Task<RefreshToken?> GetByTokenHashWithUserAsync(
        string tokenHash,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Tokens.FirstOrDefault(t => t.TokenHash == tokenHash));

    public Task RevokeAllActiveForUserAsync(
        Guid userId,
        DateTimeOffset revokedAt,
        CancellationToken cancellationToken = default)
    {
        foreach (var token in Tokens.Where(t => t.UserId == userId && t.RevokedAt == null))
        {
            token.RevokedAt = revokedAt;
        }

        return Task.CompletedTask;
    }
}

public sealed class InMemoryApplicationRepository : IApplicationRepository
{
    public List<InsuranceApplication> Applications { get; } = [];

    public Task<InsuranceApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Applications.FirstOrDefault(a => a.Id == id));

    public Task<InsuranceApplication?> GetByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Applications.FirstOrDefault(a => a.Id == id));

    public Task<bool> ExistsByApplicationNumberAsync(
        string applicationNumber,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = Applications.Where(a => a.ApplicationNumber == applicationNumber);
        if (excludeId.HasValue)
        {
            query = query.Where(a => a.Id != excludeId.Value);
        }

        return Task.FromResult(query.Any());
    }

    public Task<(IReadOnlyList<InsuranceApplication> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        ApplicationStatus? status,
        bool sortAscending,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<InsuranceApplication> query = Applications;

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        var totalCount = query.Count();
        if (totalCount == 0)
        {
            return Task.FromResult<(IReadOnlyList<InsuranceApplication>, int)>(([], 0));
        }

        query = sortAscending
            ? query.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            : query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id);

        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult<(IReadOnlyList<InsuranceApplication>, int)>((items, totalCount));
    }

    public Task AddAsync(InsuranceApplication application, CancellationToken cancellationToken = default)
    {
        Applications.Add(application);
        return Task.CompletedTask;
    }

    public void Remove(InsuranceApplication application) => Applications.Remove(application);
}

public sealed class InMemoryApplicationImageRepository : IApplicationImageRepository
{
    public List<ApplicationImage> Images { get; } = [];

    public Task<IReadOnlyList<ApplicationImageResponse>> GetMetadataByApplicationIdAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ApplicationImageResponse> list = Images
            .Where(i => i.ApplicationId == applicationId)
            .OrderBy(i => i.CreatedAt)
            .ThenBy(i => i.Id)
            .Select(i => new ApplicationImageResponse(
                i.Id,
                i.ApplicationId,
                i.FileName,
                i.ContentType,
                i.FileSize,
                i.CreatedAt))
            .ToList();

        return Task.FromResult(list);
    }

    public Task<ApplicationImage?> GetByIdAsync(Guid imageId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Images.FirstOrDefault(i => i.Id == imageId));

    public Task<ApplicationImage?> GetByIdAsNoTrackingAsync(Guid imageId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Images.FirstOrDefault(i => i.Id == imageId));

    public Task AddAsync(ApplicationImage image, CancellationToken cancellationToken = default)
    {
        Images.Add(image);
        return Task.CompletedTask;
    }

    public void Remove(ApplicationImage image) => Images.Remove(image);
}

public sealed class InMemoryDashboardRepository : IDashboardRepository
{
    private readonly List<InsuranceApplication> _applications;

    public InMemoryDashboardRepository(List<InsuranceApplication> applications)
    {
        _applications = applications;
    }

    public Task<IReadOnlyDictionary<ApplicationStatus, int>> GetStatusCountsAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyDictionary<ApplicationStatus, int> counts = _applications
            .GroupBy(a => a.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        return Task.FromResult(counts);
    }
}
