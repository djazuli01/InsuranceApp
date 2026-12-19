namespace InsuranceApp.Api.RateLimiting;

public static class RateLimitPolicies
{
    public const string Register = "auth-register";
    public const string Login = "auth-login";
}

public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimiting";

    public int RegisterPermitLimit { get; set; } = 10;
    public int RegisterWindowSeconds { get; set; } = 60;
    public int LoginPermitLimit { get; set; } = 5;
    public int LoginWindowSeconds { get; set; } = 60;
}
