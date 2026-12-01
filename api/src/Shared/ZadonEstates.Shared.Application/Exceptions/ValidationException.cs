namespace ZadonEstates.Shared.Application.Exceptions;

public class DomainValidationException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public class NotFoundException(string message) : Exception(message) { }
public class ForbiddenException(string message = "Access denied") : Exception(message) { }
public class ConflictException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
