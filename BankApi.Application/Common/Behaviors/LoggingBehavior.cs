using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("Handling {RequestName}", name);
        var watch = Stopwatch.StartNew();

        var response = await next();

        logger.LogInformation(
            "Handled {RequestName} in {ElapsedMs} ms",
            name,
            watch.ElapsedMilliseconds);

        return response;
    }
}