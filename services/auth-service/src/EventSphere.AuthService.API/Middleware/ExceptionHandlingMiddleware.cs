using System.Net;
using System.Text.Json;
using FluentValidation;
using EventSphere.AuthService.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EventSphere.AuthService.API.Middleware;

/// <summary>
/// Global Exception Handling Middleware
///
/// This is the single place where exceptions are caught and converted to
/// RFC 7807 ProblemDetails responses (the standard for HTTP APIs).
///
/// Why catch here rather than in controllers?
/// - Controllers would duplicate try/catch blocks
/// - Consistency: same error format for ALL endpoints
/// - Separation: handlers throw meaningful exceptions, middleware maps them
///
/// Exception → HTTP Status mapping:
/// DomainException       → 400 Bad Request
/// NotFoundException     → 404 Not Found
/// ForbiddenException    → 403 Forbidden
/// AuthenticationException→ 401 Unauthorized
/// ValidationException   → 422 Unprocessable Entity (with field errors)
/// Everything else       → 500 Internal Server Error (sanitized — no stack traces to client)
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation failed: {Errors}",
                string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)));

            context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            await WriteErrorResponse(context, new ProblemDetails
            {
                Title = "Validation Failed",
                Status = 422,
                Type = "https://tools.ietf.org/html/rfc4918#section-11.2",
                Detail = "One or more validation errors occurred.",
                Extensions =
                {
                    ["errors"] = ex.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray())
                }
            });
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Not found: {Message}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await WriteErrorResponse(context, new ProblemDetails
            {
                Title = "Resource Not Found",
                Status = 404,
                Detail = ex.Message,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4"
            });
        }
        catch (ForbiddenException ex)
        {
            _logger.LogWarning("Forbidden: {Message}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await WriteErrorResponse(context, new ProblemDetails
            {
                Title = "Forbidden",
                Status = 403,
                Detail = ex.Message,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3"
            });
        }
        catch (AuthenticationException ex)
        {
            // Do NOT log details — attacker could use timing to enumerate accounts
            _logger.LogWarning("Authentication failed for request {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await WriteErrorResponse(context, new ProblemDetails
            {
                Title = "Authentication Failed",
                Status = 401,
                Detail = ex.Message,
                Type = "https://tools.ietf.org/html/rfc7235#section-3.1"
            });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning("Domain rule violated: {Code} — {Message}", ex.Code, ex.Message);
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await WriteErrorResponse(context, new ProblemDetails
            {
                Title = "Business Rule Violation",
                Status = 400,
                Detail = ex.Message,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Extensions = { ["code"] = ex.Code }
            });
        }
        catch (Exception ex)
        {
            // NEVER expose internal details to the client — log full details server-side
            var traceId = context.TraceIdentifier;
            _logger.LogError(ex,
                "Unhandled exception. TraceId: {TraceId}, Path: {Path}",
                traceId,
                context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await WriteErrorResponse(context, new ProblemDetails
            {
                Title = "An unexpected error occurred",
                Status = 500,
                Detail = "An error occurred processing your request. Please try again or contact support.",
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Extensions = { ["traceId"] = traceId }
            });
        }
    }

    private static async Task WriteErrorResponse(HttpContext context, ProblemDetails problem)
    {
        problem.Instance = context.Request.Path;

        // Add correlation ID to response for support tracing
        if (context.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
        {
            problem.Extensions["correlationId"] = correlationId.ToString();
        }

        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}

/// <summary>
/// Correlation ID Middleware
///
/// Propagates or generates a Correlation ID for distributed tracing.
/// Every log entry, Service Bus message, and HTTP response includes this ID.
/// Enables reconstructing the full flow of a request across services.
///
/// Convention: X-Correlation-ID header (de facto standard)
/// </summary>
public sealed class CorrelationIdMiddleware
{
    private const string CorrelationIdHeader = "X-Correlation-ID";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        // Use incoming correlation ID (from API Gateway or upstream service)
        // or generate a new one if this is the origin of the request
        var correlationId = context.Request.Headers[CorrelationIdHeader].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        // Make it available throughout the request pipeline
        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        // Enrich all Serilog log entries with the correlation ID
        using var _ = Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId);

        await _next(context);
    }
}
