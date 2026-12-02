// Make DomainValidationException available without individual using directives (GEN-ARC-02)
global using DomainValidationException = ZadonEstates.Shared.Domain.Exceptions.DomainValidationException;

using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ZadonEstates.UnitTests")]
