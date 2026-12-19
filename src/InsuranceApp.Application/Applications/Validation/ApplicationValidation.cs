using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Application.Applications.Validation;

public sealed record ValidatedApplicationQuery(
    int Page,
    int PageSize,
    ApplicationStatus? Status,
    bool SortAscending);

public static class ApplicationValidation
{
    public const int MaxApplicationNumberLength = 50;
    public const int MaxCustomerNameLength = 200;
    public const int MaxProductCodeLength = 50;
    public const decimal MaxPremium = 9999999999999999.99m; // numeric(18,2)

    private static readonly string[] ValidStatuses = Enum.GetNames<ApplicationStatus>();

    public static Dictionary<string, string[]> ValidateCreate(CreateApplicationRequest? request)
    {
        return ValidateCommonFields(
            request?.ApplicationNumber,
            request?.CustomerName,
            request?.ProductCode,
            request?.Premium);
    }

    public static (Dictionary<string, string[]> Errors, ApplicationStatus? ParsedStatus) ValidateUpdate(
        UpdateApplicationRequest? request)
    {
        var errors = ValidateCommonFields(
            request?.ApplicationNumber,
            request?.CustomerName,
            request?.ProductCode,
            request?.Premium);

        ApplicationStatus? parsedStatus = null;
        if (request?.Status is not null)
        {
            if (TryParseStatus(request.Status, out var status))
            {
                parsedStatus = status;
            }
            else
            {
                errors["status"] =
                    [$"Status must be one of: {string.Join(", ", ValidStatuses)}."];
            }
        }

        return (errors, parsedStatus);
    }

    public static (Dictionary<string, string[]> Errors, ValidatedApplicationQuery? Query) ValidateQuery(
        ApplicationQueryParameters? parameters)
    {
        var errors = new Dictionary<string, string[]>();
        var page = parameters?.Page ?? ApplicationQueryParameters.DefaultPage;
        var pageSize = parameters?.PageSize ?? ApplicationQueryParameters.DefaultPageSize;

        if (page < 1)
        {
            errors["page"] = ["Page must be 1 or greater."];
        }

        if (pageSize < 1 || pageSize > ApplicationQueryParameters.MaxPageSize)
        {
            errors["pageSize"] = [$"Page size must be between 1 and {ApplicationQueryParameters.MaxPageSize}."];
        }

        ApplicationStatus? statusFilter = null;
        if (!string.IsNullOrWhiteSpace(parameters?.Status))
        {
            if (TryParseStatus(parameters.Status, out var parsed))
            {
                statusFilter = parsed;
            }
            else
            {
                errors["status"] =
                    [$"Status must be one of: {string.Join(", ", ValidStatuses)}."];
            }
        }

        var sortAscending = false;
        var rawSort = string.IsNullOrWhiteSpace(parameters?.Sort)
            ? ApplicationQueryParameters.DefaultSort
            : parameters.Sort.Trim();

        if (string.Equals(rawSort, "createdAt asc", StringComparison.OrdinalIgnoreCase))
        {
            sortAscending = true;
        }
        else if (string.Equals(rawSort, "createdAt desc", StringComparison.OrdinalIgnoreCase))
        {
            sortAscending = false;
        }
        else
        {
            errors["sort"] = ["Sort must be 'createdAt asc' or 'createdAt desc'."];
        }

        if (errors.Count > 0)
        {
            return (errors, null);
        }

        return (errors, new ValidatedApplicationQuery(page, pageSize, statusFilter, sortAscending));
    }

    public static bool TryParseStatus(string value, out ApplicationStatus status)
    {
        status = default;
        var trimmed = value.Trim();

        // Reject numeric enum strings such as "0" or "99" — require explicit status names.
        if (int.TryParse(trimmed, out _))
        {
            return false;
        }

        return Enum.TryParse(trimmed, ignoreCase: true, out status) && Enum.IsDefined(status);
    }

    private static Dictionary<string, string[]> ValidateCommonFields(
        string? applicationNumber,
        string? customerName,
        string? productCode,
        decimal? premium)
    {
        var errors = new Dictionary<string, string[]>();

        ValidateRequiredString(
            errors,
            "applicationNumber",
            "Application number",
            applicationNumber,
            MaxApplicationNumberLength);

        ValidateRequiredString(
            errors,
            "customerName",
            "Customer name",
            customerName,
            MaxCustomerNameLength);

        ValidateRequiredString(
            errors,
            "productCode",
            "Product code",
            productCode,
            MaxProductCodeLength);

        var premiumErrors = new List<string>();
        if (!premium.HasValue)
        {
            premiumErrors.Add("Premium is required.");
        }
        else
        {
            if (premium.Value <= 0)
            {
                premiumErrors.Add("Premium must be greater than zero.");
            }
            else if (premium.Value > MaxPremium)
            {
                premiumErrors.Add("Premium exceeds the maximum allowed amount.");
            }

            if (decimal.Round(premium.Value, 2) != premium.Value)
            {
                premiumErrors.Add("Premium must have at most 2 decimal places.");
            }
        }

        if (premiumErrors.Count > 0)
        {
            errors["premium"] = premiumErrors.ToArray();
        }

        return errors;
    }

    private static void ValidateRequiredString(
        Dictionary<string, string[]> errors,
        string key,
        string label,
        string? value,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[key] = [$"{label} is required."];
            return;
        }

        if (value.Trim().Length > maxLength)
        {
            errors[key] = [$"{label} must not exceed {maxLength} characters."];
        }
    }
}
