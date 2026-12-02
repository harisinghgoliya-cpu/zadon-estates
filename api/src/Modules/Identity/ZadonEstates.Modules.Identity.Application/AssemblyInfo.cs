// Make DomainValidationException available without individual using directives (GEN-ARC-02)
global using DomainValidationException = ZadonEstates.Shared.Domain.Exceptions.DomainValidationException;

using System.Runtime.CompilerServices;

// Allow unit test project to access internal types (command handlers for direct handler tests)
[assembly: InternalsVisibleTo("ZadonEstates.UnitTests")]
