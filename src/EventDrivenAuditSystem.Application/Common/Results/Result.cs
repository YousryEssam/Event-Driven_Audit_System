namespace EventDrivenAuditSystem.Application.Common.Results;

public class Result
{
    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }

    public static Result Success() => new(true, null);

    public static Result Failure(Error error) => new(false, error);

    public static Result Validation(string message, string code = "Validation")
        => Failure(new Error(code, message, ErrorType.Validation));

    public static Result NotFound(string message, string code = "NotFound")
        => Failure(new Error(code, message, ErrorType.NotFound));

    public static Result Conflict(string message, string code = "Conflict")
        => Failure(new Error(code, message, ErrorType.Conflict));

    public static Result Unexpected(string message, string code = "Unexpected")
        => Failure(new Error(code, message, ErrorType.Unexpected));
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value) : base(true, null)
    {
        _value = value;
    }

    private Result(Error error) : base(false, error)
    {
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Result does not contain a value for failure state.");

    public static Result<T> Success(T value) => new(value);

    public static Result<T> Failure(Error error) => new(error);

    public static Result<T> Validation(string message, string code = "Validation")
        => Failure(new Error(code, message, ErrorType.Validation));

    public static Result<T> NotFound(string message, string code = "NotFound")
        => Failure(new Error(code, message, ErrorType.NotFound));

    public static Result<T> Conflict(string message, string code = "Conflict")
        => Failure(new Error(code, message, ErrorType.Conflict));

    public static Result<T> Unexpected(string message, string code = "Unexpected")
        => Failure(new Error(code, message, ErrorType.Unexpected));
}
