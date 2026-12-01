// Make DomainValidationException available throughout all Application-layer code
// without requiring individual using directives. Domain entities use the same type
// from Shared.Domain.Exceptions, so there is no dependency on Application (GEN-ARC-02).
global using DomainValidationException = ZadonEstates.Shared.Domain.Exceptions.DomainValidationException;
