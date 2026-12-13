namespace BankApi.Application.Common.Exceptions
{
    public sealed class NotFoundExceptions(string resource, object key)
        : Exception($"{resource} '{key}' was not found");

    public sealed class BusinessRuleException(string message, int statusCode = 422)
        : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }

    public sealed class ConcurrencyException(string message, Exception? inner = null)
    : Exception(message, inner);

    public sealed class UnauthorizedException(string message = "Invalid email or password.")
    : Exception(message);

    public sealed class ForbiddenAccessException(string message = "You are not allowed to access this resource.")
        : Exception(message);
}
