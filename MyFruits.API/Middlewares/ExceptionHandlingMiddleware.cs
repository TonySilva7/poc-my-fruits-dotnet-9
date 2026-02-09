using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyFruits.Application.Exceptions;
using MyFruits.Domain.Exceptions;

namespace MyFruits.API.Middlewares;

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
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var status = HttpStatusCode.InternalServerError;
        var title = "An unexpected error occurred";
        var errors = new Dictionary<string, string[]>();
        string? errorCode = null;

        switch (exception)
        {
            case ValidationException validation:
                status = validation.StatusCode;
                title = validation.Message;
                errors = validation.Errors.ToDictionary(k => k.Key, v => v.Value);
                errorCode = validation.ErrorCode;
                break;
            case ApiException apiEx:
                status = apiEx.StatusCode;
                title = apiEx.Message;
                errorCode = apiEx.ErrorCode;
                break;
            case DomainException domainEx:
                status = HttpStatusCode.BadRequest;
                title = domainEx.Message;
                errorCode = domainEx.Code;
                break;
            default:
                _logger.LogError(exception, "Unhandled exception");
                break;
        }

        var problem = new ProblemDetails
        {
            Title = title,
            Status = (int)status,
            Detail = exception.Message,
            Extensions = { ["traceId"] = context.TraceIdentifier }
        };

        if (!string.IsNullOrWhiteSpace(errorCode))
        {
            problem.Extensions["code"] = errorCode;
        }

        if (errors.Count > 0)
        {
            problem.Extensions["errors"] = errors;
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problem.Status ?? (int)HttpStatusCode.InternalServerError;
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
