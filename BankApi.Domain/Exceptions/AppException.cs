namespace BankApi.Domain.Exceptions;

public enum ExceptionStatusCode
{
    Unauthenticated,
    PermissionDenied,
    NotFound,
    AlreadyExists,
    FailedPrecondition
}

public class AppException(ExceptionStatusCode code, string message, Exception? inner = null)
    : Exception(message, inner)
{
    public ExceptionStatusCode Code { get; } = code;

    public static AppException Unauthenticated(string message)
        => new(ExceptionStatusCode.Unauthenticated, message);

    public static AppException PermissionDenied(string message = "You are not allowed to access this resource.")
        => new(ExceptionStatusCode.PermissionDenied, message);

    public static AppException NotFound(string message)
        => new(ExceptionStatusCode.NotFound, message);

    public static AppException AlreadyExists(string message, Exception? inner = null)
        => new(ExceptionStatusCode.AlreadyExists, message, inner);

    public static AppException FailedPrecondition(string message)
        => new(ExceptionStatusCode.FailedPrecondition, message);
}