using System.Reflection;
using InsuranceApp.Api.Controllers;
using InsuranceApp.Api.RateLimiting;
using InsuranceApp.Application.Dashboard.Services;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Domain.Enums;
using InsuranceApp.UnitTests.Fakes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace InsuranceApp.UnitTests;

public class DashboardAndAccessRulesTests
{
    [Fact]
    public async Task DashboardSummary_WhenDatabaseEmpty_ReturnsAllZeros()
    {
        var service = new DashboardService(new InMemoryDashboardRepository([]));

        var summary = await service.GetSummaryAsync();

        Assert.Equal(0, summary.TotalApplications);
        Assert.Equal(0, summary.SubmittedCount);
        Assert.Equal(0, summary.UnderwritingCount);
        Assert.Equal(0, summary.ApprovedCount);
        Assert.Equal(0, summary.RejectedCount);
    }

    [Fact]
    public async Task DashboardSummary_ComputesExactCountsPerStatus()
    {
        var apps = new List<InsuranceApplication>
        {
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Submitted },
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Submitted },
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Submitted },
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Underwriting },
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Underwriting },
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Approved },
            new() { Id = Guid.NewGuid(), Status = ApplicationStatus.Rejected }
        };

        var service = new DashboardService(new InMemoryDashboardRepository(apps));
        var summary = await service.GetSummaryAsync();

        Assert.Equal(7, summary.TotalApplications);
        Assert.Equal(3, summary.SubmittedCount);
        Assert.Equal(2, summary.UnderwritingCount);
        Assert.Equal(1, summary.ApprovedCount);
        Assert.Equal(1, summary.RejectedCount);
    }

    [Fact]
    public void DashboardController_AllowsAnonymousPublicAccess()
    {
        var type = typeof(DashboardController);

        Assert.NotNull(type.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.Null(type.GetCustomAttribute<AuthorizeAttribute>());
    }

    [Theory]
    [InlineData(typeof(ApplicationsController))]
    [InlineData(typeof(ImagesController))]
    public void ProtectedControllers_RequireAuthorizationAtClassLevel(Type controllerType)
    {
        Assert.NotNull(controllerType.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Null(controllerType.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void AuthController_AppliesExpectedAuthAndRateLimitAttributes()
    {
        var type = typeof(AuthController);

        var register = type.GetMethod(nameof(AuthController.Register))!;
        var login = type.GetMethod(nameof(AuthController.Login))!;
        var refresh = type.GetMethod(nameof(AuthController.Refresh))!;
        var logout = type.GetMethod(nameof(AuthController.Logout))!;

        Assert.NotNull(register.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.Equal(
            RateLimitPolicies.Register,
            register.GetCustomAttribute<EnableRateLimitingAttribute>()?.PolicyName);

        Assert.NotNull(login.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.Equal(
            RateLimitPolicies.Login,
            login.GetCustomAttribute<EnableRateLimitingAttribute>()?.PolicyName);

        Assert.NotNull(refresh.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(logout.GetCustomAttribute<AuthorizeAttribute>());
    }
}
