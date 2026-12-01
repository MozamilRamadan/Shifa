
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shifa.Application.Exceptions;

namespace Shifa.API.Exceptions;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException)
        {
            return false;
        }

        var (statusCode, title) = exception switch
        {
            DbUpdateException ex
                when IsAppointmentOverlapViolation(ex) =>
                (StatusCodes.Status409Conflict,
                 "Appointment time conflict."),

            ConflictException =>
                (StatusCodes.Status409Conflict, "Conflict."),

            NotFoundException =>
                (StatusCodes.Status404NotFound, "Resource not found."),

            ForbiddenException =>
                (StatusCodes.Status403Forbidden, "Access denied."),

            ArgumentException =>
                (StatusCodes.Status400BadRequest, "Invalid request."),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "An unexpected error occurred.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title
        };

        if (statusCode != StatusCodes.Status500InternalServerError)
        {
            problemDetails.Detail =
                statusCode == StatusCodes.Status409Conflict
                && IsAppointmentOverlapViolation(exception)
                    ? "The doctor already has an appointment during this time."
                    : exception.Message;
        }

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }

    private static bool IsAppointmentOverlapViolation(
        Exception exception)
    {
        var baseException = exception.GetBaseException();

        return baseException is PostgresException postgresException
            && postgresException.SqlState == "23P01"
            && postgresException.ConstraintName
                == "EX_Appointment_Doctor_TimeRange";
    }
}
