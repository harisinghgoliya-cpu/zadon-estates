using FluentValidation;
using MediatR;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Shared.Application.Behaviours;

// GEN-ARC-02: Validation lives in FluentValidation validators, not handlers/controllers.
// This pipeline behaviour runs all registered validators before the handler.
public sealed class ValidationPipelineBehaviour<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        var failures = validators
            .Select(v => v.Validate(context))
            .SelectMany(r => r.Errors)
            .Where(e => e is not null)
            .ToList();

        if (failures.Count > 0)
        {
            // Use the first error code if set via WithErrorCode(); default to COMMON_VALIDATION_FAILED
            var firstCode = failures.FirstOrDefault()?.ErrorCode;
            var code = !string.IsNullOrEmpty(firstCode)
                       && !firstCode.StartsWith("Predicate", StringComparison.Ordinal)
                       && !firstCode.StartsWith("Regular", StringComparison.Ordinal)
                ? firstCode
                : "COMMON_VALIDATION_FAILED";

            var message = string.Join("; ", failures.Select(f => f.ErrorMessage));
            throw new DomainValidationException(code, message);
        }

        return await next();
    }
}
