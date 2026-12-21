using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Application.Auth.DTOs;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Dashboard.DTOs;
using InsuranceApp.Application.Images.DTOs;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace InsuranceApp.Api.Swagger;

/// <summary>
/// Populates realistic request and response examples in the OpenAPI/Swagger specification.
/// </summary>
public sealed class SwaggerExamplesSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        schema.Example = context.Type switch
        {
            var t when t == typeof(RegisterRequest) => new OpenApiObject
            {
                ["username"] = new OpenApiString("john.doe"),
                ["password"] = new OpenApiString("Password123")
            },
            var t when t == typeof(RegisterResponse) => new OpenApiObject
            {
                ["id"] = new OpenApiString("d290f1ee-6c54-4b01-90e6-d701748f0851"),
                ["username"] = new OpenApiString("john.doe")
            },
            var t when t == typeof(LoginRequest) => new OpenApiObject
            {
                ["username"] = new OpenApiString("john.doe"),
                ["password"] = new OpenApiString("Password123")
            },
            var t when t == typeof(LoginResponse) => new OpenApiObject
            {
                ["accessToken"] = new OpenApiString("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."),
                ["refreshToken"] = new OpenApiString("opaque-base64url-refresh-token"),
                ["expiresAt"] = new OpenApiString("2026-12-20T10:15:00Z")
            },
            var t when t == typeof(RefreshTokenRequest) => new OpenApiObject
            {
                ["refreshToken"] = new OpenApiString("opaque-base64url-refresh-token")
            },
            var t when t == typeof(LogoutRequest) => new OpenApiObject
            {
                ["refreshToken"] = new OpenApiString("opaque-base64url-refresh-token")
            },
            var t when t == typeof(CreateApplicationRequest) => new OpenApiObject
            {
                ["applicationNumber"] = new OpenApiString("APP-0001"),
                ["customerName"] = new OpenApiString("Budi Santoso"),
                ["productCode"] = new OpenApiString("LIFE-01"),
                ["premium"] = new OpenApiDouble(1200.00)
            },
            var t when t == typeof(UpdateApplicationRequest) => new OpenApiObject
            {
                ["applicationNumber"] = new OpenApiString("APP-0001"),
                ["customerName"] = new OpenApiString("Budi Santoso"),
                ["productCode"] = new OpenApiString("LIFE-01"),
                ["premium"] = new OpenApiDouble(1350.50),
                ["status"] = new OpenApiString("Underwriting")
            },
            var t when t == typeof(ApplicationResponse) => new OpenApiObject
            {
                ["id"] = new OpenApiString("a1000000-0000-4000-8000-000000000001"),
                ["applicationNumber"] = new OpenApiString("APP-0001"),
                ["customerName"] = new OpenApiString("Budi Santoso"),
                ["productCode"] = new OpenApiString("LIFE-01"),
                ["premium"] = new OpenApiDouble(1200.00),
                ["status"] = new OpenApiString("Submitted"),
                ["createdAt"] = new OpenApiString("2026-12-19T09:00:00Z"),
                ["updatedAt"] = new OpenApiString("2026-12-19T09:00:00Z")
            },
            var t when t == typeof(ApplicationImageResponse) => new OpenApiObject
            {
                ["id"] = new OpenApiString("b2000000-0000-4000-8000-000000000001"),
                ["applicationId"] = new OpenApiString("a1000000-0000-4000-8000-000000000001"),
                ["fileName"] = new OpenApiString("id-card.png"),
                ["contentType"] = new OpenApiString("image/png"),
                ["fileSize"] = new OpenApiLong(245760),
                ["createdAt"] = new OpenApiString("2026-12-19T10:30:00Z")
            },
            var t when t == typeof(DashboardSummaryResponse) => new OpenApiObject
            {
                ["totalApplications"] = new OpenApiInteger(25),
                ["submittedCount"] = new OpenApiInteger(10),
                ["underwritingCount"] = new OpenApiInteger(8),
                ["approvedCount"] = new OpenApiInteger(5),
                ["rejectedCount"] = new OpenApiInteger(2)
            },
            var t when t == typeof(PagedResponse<ApplicationResponse>) => new OpenApiObject
            {
                ["data"] = new OpenApiArray
                {
                    new OpenApiObject
                    {
                        ["id"] = new OpenApiString("a1000000-0000-4000-8000-000000000001"),
                        ["applicationNumber"] = new OpenApiString("APP-0001"),
                        ["customerName"] = new OpenApiString("Budi Santoso"),
                        ["productCode"] = new OpenApiString("LIFE-01"),
                        ["premium"] = new OpenApiDouble(1200.00),
                        ["status"] = new OpenApiString("Submitted"),
                        ["createdAt"] = new OpenApiString("2026-12-19T09:00:00Z"),
                        ["updatedAt"] = new OpenApiString("2026-12-19T09:00:00Z")
                    }
                },
                ["page"] = new OpenApiInteger(1),
                ["pageSize"] = new OpenApiInteger(10),
                ["totalCount"] = new OpenApiInteger(25),
                ["totalPages"] = new OpenApiInteger(3)
            },
            _ => schema.Example
        };
    }
}
