using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.Api.Middleware;

// GEN-API-06: All errors returned as RFC 7807 Problem Details with a rulebook error code
internal sealed class ProblemDetailsExceptionHandler(IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, code) = exception switch
        {
            DomainValidationException dve when dve.Code == "COMMON_VALIDATION_FAILED" => (400, dve.Code),
            DomainValidationException dve when dve.Code.Contains("EXPIRED", StringComparison.Ordinal) => (422, dve.Code),
            DomainValidationException dve => (422, dve.Code),
            ConflictException ce when ce.Code.Contains("RATE_LIMITED", StringComparison.Ordinal) || ce.Code.Contains("LOCKED", StringComparison.Ordinal) => (429, ce.Code),
            ConflictException ce => (409, ce.Code),
            UnauthorizedException ue => (401, ue.Code),
            ForbiddenException => (403, "COMMON_FORBIDDEN"),
            NotFoundException => (404, "COMMON_NOT_FOUND"),
            _ => (500, "COMMON_INTERNAL_ERROR")
        };

        httpContext.Response.StatusCode = statusCode;

        var pd = new ProblemDetails
        {
            Status = statusCode,
            Title = GetTitle(statusCode),
            Detail = exception.Message,
            Extensions = { ["code"] = code },
        };

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = pd,
            Exception = exception,
        });

        return true;
    }

    private static string GetTitle(int status)
    {
        return status switch
        {
            400 => "Validation Failed",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            409 => "Conflict",
            422 => "Unprocessable Content",
            429 => "Too Many Requests",
            _ => "Internal Server Error",
        };
    }
}
