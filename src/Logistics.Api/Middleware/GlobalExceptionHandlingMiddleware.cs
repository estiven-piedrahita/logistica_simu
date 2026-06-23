using System.Diagnostics;
using System.Runtime.ExceptionServices;
using Logistics.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Api.Middleware;

public sealed class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);

            await WriteProblemDetailsAsync(context, exception);
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            ExceptionDispatchInfo.Capture(exception).Throw();
        }

        context.Response.Clear();
        context.Response.StatusCode = GetStatusCode(exception);
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = context.Response.StatusCode,
            Title = GetTitle(exception),
            Detail = GetDetail(exception),
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            DomainException => StatusCodes.Status400BadRequest,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            ArgumentException => StatusCodes.Status400BadRequest,
            BadHttpRequestException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    private static string GetTitle(Exception exception)
    {
        return exception switch
        {
            UnauthorizedAccessException => "Authentication failed.",
            DomainException => "Invalid request.",
            InvalidOperationException => "Invalid request.",
            ArgumentException => "Invalid request.",
            BadHttpRequestException => "Invalid request.",
            _ => "An unexpected error occurred."
        };
    }

    private static string GetDetail(Exception exception)
    {
        return exception switch
        {
            UnauthorizedAccessException => "Authentication or authorization failed.",
            DomainException => "The request is invalid.",
            InvalidOperationException => "The request is invalid.",
            ArgumentException => "The request is invalid.",
            BadHttpRequestException => "The request is invalid.",
            _ => "The request could not be completed."
        };
    }
}
