using System.Net;
using System.Text.Json;
using AppValidationException = SportsCommunity.Application.Common.Exceptions.ValidationException;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsCommunity.Application.Common.Exceptions;

namespace SportsCommunity.API.Middleware;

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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, "Not Found", exception.Message),
            ForbiddenException => (HttpStatusCode.Forbidden, "Forbidden", exception.Message),
            ConflictException => (HttpStatusCode.Conflict, "Conflict", exception.Message),
            AppValidationException => (HttpStatusCode.BadRequest, "Validation Failed", exception.Message),
            DbUpdateException dbEx => (HttpStatusCode.BadRequest, "Save Failed", GetDbUpdateMessage(dbEx)),
            _ => (HttpStatusCode.InternalServerError, "Internal Server Error", exception.Message)
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        object body = exception switch
        {
            AppValidationException ve => new ValidationProblemDetails(ve.Errors)
            {
                Status = (int)statusCode,
                Title = title
            },
            _ => new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = detail
            }
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(body));
    }

    private static string GetDbUpdateMessage(DbUpdateException exception)
    {
        var inner = exception.InnerException?.Message ?? exception.Message;
        if (inner.Contains("UNIQUE constraint failed: users.Email", StringComparison.OrdinalIgnoreCase)
            || inner.Contains("IX_users_Email", StringComparison.OrdinalIgnoreCase))
        {
            return "This email is already registered to another account. Please use a different email.";
        }

        return "Could not save your changes. Please check your details and try again.";
    }
}
