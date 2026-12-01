namespace ZadonEstates.Shared.Domain.Exceptions;

/// <summary>
/// Thrown by domain entities and value objects when a business rule is violated.
/// Maps to HTTP 422 Unprocessable Entity in the API layer.
/// </summary>
public class DomainValidationException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
