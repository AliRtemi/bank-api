namespace BankApi.Application.Common.Exceptions
{
    public sealed class NotFoundExceptions(string resource, object key)
        : Exception($"{resource} '{key}' was not found");

    public sealed class BusinessRuleException(string message, int statusCode = 422)
        : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }
}
