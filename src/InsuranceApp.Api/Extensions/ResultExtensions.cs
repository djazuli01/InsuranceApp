using InsuranceApp.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApp.Api.Extensions;

public static class ResultExtensions
{
    public static ActionResult ToProblemResult<T>(this ControllerBase controller, Result<T> result)
    {
        return result.ErrorType switch
        {
            ErrorType.Validation => controller.ValidationProblem(
                new ValidationProblemDetails(
                    result.ValidationErrors is null
                        ? new Dictionary<string, string[]>()
                        : new Dictionary<string, string[]>(result.ValidationErrors))
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation Failed",
                    Detail = result.ErrorMessage,
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1"
                }),

            ErrorType.Unauthorized => controller.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Unauthorized",
                detail: result.ErrorMessage,
                type: "https://tools.ietf.org/html/rfc7235#section-3.1"),

            ErrorType.Forbidden => controller.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: result.ErrorMessage,
                type: "https://tools.ietf.org/html/rfc7231#section-6.5.3"),

            ErrorType.NotFound => controller.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found",
                detail: result.ErrorMessage,
                type: "https://tools.ietf.org/html/rfc7231#section-6.5.4"),

            ErrorType.Conflict => controller.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: result.ErrorMessage,
                type: "https://tools.ietf.org/html/rfc7231#section-6.5.8"),

            ErrorType.PayloadTooLarge => controller.Problem(
                statusCode: StatusCodes.Status413PayloadTooLarge,
                title: "Payload Too Large",
                detail: result.ErrorMessage,
                type: "https://tools.ietf.org/html/rfc7231#section-6.5.11"),

            _ => controller.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: "An unexpected error occurred.")
        };
    }
}
