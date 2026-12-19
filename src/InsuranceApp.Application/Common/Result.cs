namespace InsuranceApp.Application.Common;

public enum ErrorType
{
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
    PayloadTooLarge
}

public sealed class Result<T>
{
    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
    }

    private Result(
        ErrorType errorType,
        string errorMessage,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        IsSuccess = false;
        ErrorType = errorType;
        ErrorMessage = errorMessage;
        ValidationErrors = validationErrors;
    }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public ErrorType? ErrorType { get; }
    public string? ErrorMessage { get; }
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }

    public static Result<T> Success(T value) => new(value);

    public static Result<T> ValidationFailure(
        IReadOnlyDictionary<string, string[]> errors,
        string message = "One or more validation errors occurred.") =>
        new(Common.ErrorType.Validation, message, errors);

    public static Result<T> Conflict(string message) =>
        new(Common.ErrorType.Conflict, message);

    public static Result<T> Unauthorized(string message) =>
        new(Common.ErrorType.Unauthorized, message);

    public static Result<T> NotFound(string message) =>
        new(Common.ErrorType.NotFound, message);

    public static Result<T> Forbidden(string message) =>
        new(Common.ErrorType.Forbidden, message);

    public static Result<T> PayloadTooLarge(string message) =>
        new(Common.ErrorType.PayloadTooLarge, message);
}
