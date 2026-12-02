namespace ZadonEstates.Modules.Identity.Application.Abstractions;

// IDN-R01: OTP delivered to phone via SMS
// GEN-ARC-08: Provider selection from IConfiguration — never hardcode
public interface ISmsSender
{
    // phone is E.164 format (+91XXXXXXXXXX)
    // Returns true if sent successfully — do NOT throw on failure, log Warning instead
    Task<bool> SendAsync(string phone, string message, CancellationToken ct = default);
}
