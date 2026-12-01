using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using ZadonEstates.Modules.Identity.Application.Abstractions;

namespace ZadonEstates.Modules.Identity.Infrastructure.Services;

// GEN-SEC-05: field-level AES-256 encryption for phone numbers
// Never log the raw phone, the hash, or the encrypted value (LOG-04)
internal sealed class PhoneCryptoService(IConfiguration config) : IPhoneCryptoService
{
    // Dev fallback: 32 zero bytes (all-zeros key). MUST be replaced with a real key in production.
    private readonly byte[] _key = Convert.FromBase64String(
        config["Encryption:PhoneKey"] ?? Convert.ToBase64String(new byte[32]));

    public string Encrypt(string phoneE164)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();
        using var encryptor = aes.CreateEncryptor();
        var plain = Encoding.UTF8.GetBytes(phoneE164);
        var cipher = encryptor.TransformFinalBlock(plain, 0, plain.Length);

        // Prepend IV to cipher text so we can recover it on decrypt
        var combined = new byte[aes.IV.Length + cipher.Length];
        aes.IV.CopyTo(combined, 0);
        cipher.CopyTo(combined, aes.IV.Length);
        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string encrypted)
    {
        var combined = Convert.FromBase64String(encrypted);
        using var aes = Aes.Create();
        aes.Key = _key;
        var iv = combined[..16];
        var cipher = combined[16..];
        aes.IV = iv;
        using var decryptor = aes.CreateDecryptor();
        var plain = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
        return Encoding.UTF8.GetString(plain);
    }

    public string Hash(string phoneE164)
    {
        // Deterministic SHA-256 for lookup — same input always yields same output
        // Never log this result (LOG-04)
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(phoneE164));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
