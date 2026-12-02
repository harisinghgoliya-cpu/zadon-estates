namespace ZadonEstates.Shared.Application.Exceptions;

// DomainValidationException is in Shared.Domain.Exceptions (see AssemblyInfo.cs global using).
// Domain entities throw it without depending on Application (GEN-ARC-02).

public class NotFoundException(string message) : Exception(message) { }
public class ForbiddenException(string message = "Access denied") : Exception(message) { }

// Maps to HTTP 401. Carries a rulebook error code (e.g. IDN_FIREBASE_TOKEN_INVALID).
public class UnauthorizedException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public class ConflictException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
