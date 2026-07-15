using System.Text.Json;
using KinologPlatform.Api.Exceptions;

namespace KinologPlatform.Api.Middleware;

/// <summary>
/// Централізована обробка помилок. Контролери та сервіси не викликають
/// BadRequest()/StatusCode() напряму — вони кидають ApiException-нащадків,
/// а цей middleware перетворює їх на стандартизовану JSON-відповідь.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "Handled API exception: {Message}", ex.Message);
            await WriteErrorResponseAsync(context, ex.StatusCode, ex.ErrorCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteErrorResponseAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "internal_error",
                "Сталася непередбачена помилка на сервері.");
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, int statusCode, string errorCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var payload = new
        {
            error = new
            {
                code = errorCode,
                message,
                traceId = context.TraceIdentifier
            }
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseApiExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
