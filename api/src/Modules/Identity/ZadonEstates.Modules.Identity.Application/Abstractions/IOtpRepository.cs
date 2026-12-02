using ZadonEstates.Modules.Identity.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Application.Abstractions;

public interface IOtpRepository
{
    // Returns the most-recent non-used, non-expired OTP for this phone hash
    Task<OtpRecord?> FindActiveByPhoneHashAsync(string phoneHash, CancellationToken ct = default);
    Task AddAsync(OtpRecord record, CancellationToken ct = default);

    // IDN-R03: 3 sends per 15 min
    Task<int> CountSendsInWindowAsync(string phoneHash, DateTimeOffset since, CancellationToken ct = default);
    Task AddSendLogAsync(OtpSendLog log, CancellationToken ct = default);

    // IDN-R03: 10 sends per day
    Task<int> CountSendsTodayAsync(string phoneHash, DateTimeOffset dayStart, CancellationToken ct = default);
}
