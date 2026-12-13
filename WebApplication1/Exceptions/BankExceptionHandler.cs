using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using BankApi.Domain.Exceptions;
using BankApi.Application.Common.Exceptions;



namespace WebApplication1.Exceptions;

public sealed class BankExceptionHandler(
    IProblemDetailsService problems,
    ILogger<BankExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Map domain exceptions to appropriate HTTP status codes &amp; titles [10]
        var (status, title) = exception switch
        {
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ForbiddenAccessException => (StatusCodes.Status403Forbidden, "Forbidden"),
            NotFoundExceptions => (StatusCodes.Status404NotFound, "Not found"),
            ConcurrencyException => (StatusCodes.Status409Conflict, "Concurrency conflict"),
            DomainException => (StatusCodes.Status422UnprocessableEntity, "Business rule violated"),
            BusinessRuleException e => (e.StatusCode, "Business rule violated"),
            OperationCanceledException => (499, "Request canceled"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error"),
        };

        // Log unhandled server errors (500s) [10]
        if (status >= 500)
        {
            logger.LogError(exception, "Unhandled exception occurred during request execution.");
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
        };

        // Only expose exception detail messages for non-500 status codes to avoid leaking internals [10, 12]
        if(status < 500)
        {
            problem.Detail = exception.Message;
        }

        context.Response.StatusCode = status;

        // Formats response body using IProblemDetailsService [10, 12]
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = problem
        });
    }
}