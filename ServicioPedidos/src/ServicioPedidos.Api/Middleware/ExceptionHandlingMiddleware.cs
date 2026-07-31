using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ServicioPedidos.Application.Common;

namespace ServicioPedidos.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled request exception.");
            await WriteProblemDetailsAsync(context, exception);
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
    {
        var problemDetails = CreateProblemDetails(context, exception);

        context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            ValidationException validationException => (StatusCodes.Status400BadRequest, "Validation failed", validationException.Message),
            ExternalServiceException externalServiceException => (StatusCodes.Status503ServiceUnavailable, "External service unavailable", externalServiceException.Message),
            DatabaseOperationException databaseException => (StatusCodes.Status503ServiceUnavailable, "Database operation failed", databaseException.Message),
            DbUpdateException => (StatusCodes.Status500InternalServerError, "Database operation failed", "A database error occurred while processing the request."),
            SqlException => (StatusCodes.Status503ServiceUnavailable, "Database unavailable", "The database is temporarily unavailable."),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error", "An unexpected error occurred while processing the request.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        if (exception is ValidationException validationFailure && validationFailure.Errors.Count > 0)
        {
            problemDetails.Extensions["errors"] = validationFailure.Errors;
        }

        if (statusCode == StatusCodes.Status503ServiceUnavailable)
        {
            context.Response.Headers.RetryAfter = "30";
        }

        return problemDetails;
    }
}
