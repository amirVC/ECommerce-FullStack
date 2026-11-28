using System.Text.Json;
using ECommerceAPI.Exceptions;

namespace ECommerceAPI.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client disconnected (broken pipe, cancelled request). Not a server bug.
            _logger.LogInformation(
                "Request aborted by client. Method={Method}, Path={Path}, TraceId={TraceId}, Error={Error}",
                context.Request.Method, context.Request.Path, context.TraceIdentifier, ex.GetType().Name);
        }
        catch (Exception ex)
        {
            var statusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException => StatusCodes.Status400BadRequest,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };

            if (statusCode >= 500)
            {
                _logger.LogError(ex,
                    "Unhandled exception. Method={Method}, Path={Path}, StatusCode={StatusCode}, TraceId={TraceId}",
                    context.Request.Method, context.Request.Path, statusCode, context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(ex,
                    "Handled application exception. Method={Method}, Path={Path}, StatusCode={StatusCode}, TraceId={TraceId}",
                    context.Request.Method, context.Request.Path, statusCode, context.TraceIdentifier);
            }

            if (context.Response.HasStarted)
                return;

            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = new
            {
                StatusCode = statusCode,
                Message = statusCode >= 500 ? "An unexpected error occurred." : ex.Message,
                TraceId = statusCode >= 500 ? context.TraceIdentifier : null
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}