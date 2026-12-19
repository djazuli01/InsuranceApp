using System.Text.RegularExpressions;
using InsuranceApp.Application.Auth.DTOs;

namespace InsuranceApp.Application.Auth.Validation;

public static partial class AuthValidation
{
    public const int MinUsernameLength = 3;
    public const int MaxUsernameLength = 50;
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 128;

    [GeneratedRegex("^[A-Za-z0-9._-]{3,50}$", RegexOptions.CultureInvariant)]
    private static partial Regex UsernameRegex();

    public static Dictionary<string, string[]> ValidateRegister(RegisterRequest? request)
    {
        var errors = new Dictionary<string, string[]>();

        var usernameErrors = ValidateUsername(request?.Username);
        if (usernameErrors.Count > 0)
        {
            errors["username"] = usernameErrors.ToArray();
        }

        var passwordErrors = ValidatePassword(request?.Password);
        if (passwordErrors.Count > 0)
        {
            errors["password"] = passwordErrors.ToArray();
        }

        return errors;
    }

    public static Dictionary<string, string[]> ValidateLogin(LoginRequest? request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request?.Username))
        {
            errors["username"] = ["Username is required."];
        }

        if (string.IsNullOrEmpty(request?.Password))
        {
            errors["password"] = ["Password is required."];
        }

        return errors;
    }

    public static Dictionary<string, string[]> ValidateRefreshToken(RefreshTokenRequest? request)
    {
        return ValidateRequiredRefreshToken(request?.RefreshToken);
    }

    public static Dictionary<string, string[]> ValidateLogout(LogoutRequest? request)
    {
        return ValidateRequiredRefreshToken(request?.RefreshToken);
    }

    private static Dictionary<string, string[]> ValidateRequiredRefreshToken(string? refreshToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            errors["refreshToken"] = ["Refresh token is required."];
        }

        return errors;
    }

    public static string NormalizeUsername(string username) => username.ToUpperInvariant();

    private static List<string> ValidateUsername(string? username)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(username))
        {
            errors.Add("Username is required.");
            return errors;
        }

        if (username.Length < MinUsernameLength || username.Length > MaxUsernameLength)
        {
            errors.Add($"Username must be between {MinUsernameLength} and {MaxUsernameLength} characters.");
        }

        if (!UsernameRegex().IsMatch(username))
        {
            errors.Add("Username may only contain letters, digits, dots (.), underscores (_), and hyphens (-).");
        }

        return errors;
    }

    private static List<string> ValidatePassword(string? password)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(password))
        {
            errors.Add("Password is required.");
            return errors;
        }

        if (password.Length < MinPasswordLength || password.Length > MaxPasswordLength)
        {
            errors.Add($"Password must be between {MinPasswordLength} and {MaxPasswordLength} characters.");
        }

        if (!password.Any(char.IsLetter))
        {
            errors.Add("Password must contain at least one letter.");
        }

        if (!password.Any(char.IsDigit))
        {
            errors.Add("Password must contain at least one digit.");
        }

        return errors;
    }
}
