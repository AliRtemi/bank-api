using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace WebApplication1.MiddleWare;

public sealed class CorrelationIdMiddleware(
    RequestDelegate next,
    ILogger<CorrelationIdMiddleware> logger)
{
    private const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        // 1\. Read existing header or generate a new Correlation ID
        var id = context.Request.Headers[HeaderName].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        context.TraceIdentifier = id; // Set request trace identifier [6]

        // 2\. Register callback to add header right before response headers are sent [6, 7]
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = id;
            return Task.CompletedTask;
        });

        // 3\. Attach Correlation ID to all log messages written during this request [6, 7]
        using var scope = logger.BeginScope("CorrelationId: {CorrelationId}", id);

        // 4\. Time the request execution
        var stopwatch = Stopwatch.StartNew();

        await next(context); // Pass request down the pipeline [4, 6]

        // 5\. Log completion with structured message templates [6, 8]
        logger.LogInformation(
            "{Method} {Path} returned {StatusCode} in {Elapsed} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds
            );
    }
}

