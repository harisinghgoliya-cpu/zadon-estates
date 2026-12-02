using System.Runtime.CompilerServices;

// Allow unit test project to test internal services (e.g. Msg91SmsService, ConsoleSmsService)
[assembly: InternalsVisibleTo("ZadonEstates.UnitTests")]
