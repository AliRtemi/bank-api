using FluentValidation;

namespace WebApplication1.MiddleWare;

public record ErrorResponse(string Message, string? StackTrace);

public class ApiExceptionMiddleware(
    RequestDelegate next,
    IHostEnvironment env,
    ILogger<ApiExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                new { Message = "Validation failed.", Errors = errors });
        }
        catch (Exception ex)
        {
            var status = ex switch
            {
                AppException { Code: ExceptionStatusCode.Unauthenticated } => 401,
                AppException { Code: ExceptionStatusCode.PermissionDenied } => 403,
                AppException { Code: ExceptionStatusCode.NotFound } => 404,
                AppException { Code: ExceptionStatusCode.AlreadyExists } => 409,
                AppException { Code: ExceptionStatusCode.FailedPrecondition } => 412,
                OperationCanceledException => 499,
                _ => 500
            };

            if (status == 500)
                logger.LogError(ex, "Unhandled exception");

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ErrorResponse(
                status == 500 ? "An unexpected error occurred." : ex.Message,
                env.IsDevelopment() ? ex.StackTrace : null));
        }
    }
}