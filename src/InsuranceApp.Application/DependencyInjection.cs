using InsuranceApp.Application.Applications.Services;
using InsuranceApp.Application.Auth.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InsuranceApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IInsuranceApplicationService, InsuranceApplicationService>();
        return services;
    }
}
