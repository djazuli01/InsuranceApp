using InsuranceApp.Application.Applications.Services;
using InsuranceApp.Application.Auth.Services;
using InsuranceApp.Application.Dashboard.Services;
using InsuranceApp.Application.Images.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InsuranceApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IInsuranceApplicationService, InsuranceApplicationService>();
        services.AddScoped<IApplicationImageService, ApplicationImageService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
