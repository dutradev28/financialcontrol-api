namespace FinancialControl.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public Dictionary<string, string[]>? ValidationErrors { get; private set; }

    private Result(bool isSuccess, T? data, string? error, Dictionary<string, string[]>? validationErrors = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        Error = error;
        ValidationErrors = validationErrors;
    }

    public static Result<T> Success(T data) => new(true, data, null);

    public static Result<T> Failure(string error) => new(false, default, error);

    public static Result<T> ValidationFailure(Dictionary<string, string[]> errors)
        => new(false, default, "Validation failed", errors);
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public Dictionary<string, string[]>? ValidationErrors { get; private set; }

    private Result(bool isSuccess, string? error, Dictionary<string, string[]>? validationErrors = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        ValidationErrors = validationErrors;
    }

    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);

    public static Result ValidationFailure(Dictionary<string, string[]> errors)
        => new(false, "Validation failed", errors);
}
