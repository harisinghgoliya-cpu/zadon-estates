using System.Runtime.CompilerServices;

// Allow unit test project to test internal classes (e.g. AuditWriter)
[assembly: InternalsVisibleTo("ZadonEstates.UnitTests")]

// Allow module Infrastructure projects to register internal services (e.g. AuditWriter)
[assembly: InternalsVisibleTo("ZadonEstates.Modules.Identity.Infrastructure")]
[assembly: InternalsVisibleTo("ZadonEstates.Modules.Listings.Infrastructure")]
