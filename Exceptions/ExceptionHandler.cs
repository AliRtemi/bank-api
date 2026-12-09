namespace WebApplication1.Exceptions;

// Thrown when a customer or account is missing (HTTP 404) [9, 11]
public sealed class NotFoundException(string resource, object Key) : Exception($"{resource} '{Key}' was not found.");


// Thrown when business logic rules fail (HTTP 422 Unprocessable Entity or 409 Conflict) [11]
public sealed class BusinessRuleException(
    string message,
    int statusCode = StatusCodes.Status422UnprocessableEntity)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
