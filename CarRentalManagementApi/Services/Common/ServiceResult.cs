namespace CarRentalManagementApi.Services.Common;

public enum ServiceErrorType
{
    None,
    Validation,
    NotFound,
    Unauthorized,
    Forbidden,
    Conflict
}

public class ServiceResult
{
    public bool IsSuccess { get; protected init; }
    public ServiceErrorType ErrorType { get; protected init; }
    public string? ErrorMessage { get; protected init; }

    public static ServiceResult Success() => new() { IsSuccess = true };

    public static ServiceResult Failure(ServiceErrorType errorType, string message) =>
        new() { IsSuccess = false, ErrorType = errorType, ErrorMessage = message };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private init; }

    public static ServiceResult<T> Success(T data) =>
        new() { IsSuccess = true, Data = data };

    public new static ServiceResult<T> Failure(ServiceErrorType errorType, string message) =>
        new() { IsSuccess = false, ErrorType = errorType, ErrorMessage = message };
}
