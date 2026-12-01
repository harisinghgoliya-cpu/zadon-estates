using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using ZadonEstates.Modules.Verification.Application.Abstractions;

namespace ZadonEstates.Modules.Verification.Infrastructure.Services;

// VER-R02, VER-R03: AES-256 field-level encryption for DigiLocker reference and PAN
// Never log the plaintext, ciphertext, or hash values (LOG-04)
internal sealed class AesDocumentCryptoService(IConfiguration config) : IDocumentCryptoService
{
    // Dev fallback: 32 zero bytes (all-zeros key). MUST be replaced with a real key in production.
    private readonly byte[] _key = Convert.FromBase64String(
        config["Verification:EncryptionKey"] ?? Convert.ToBase64String(new byte[32]));

    public string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();
        using var encryptor = aes.CreateEncryptor();
        var plain = Encoding.UTF8.GetBytes(plainText);
        var cipher = encryptor.TransformFinalBlock(plain, 0, plain.Length);

        // Prepend IV so we can recover it on decrypt
        var combined = new byte[aes.IV.Length + cipher.Length];
        aes.IV.CopyTo(combined, 0);
        cipher.CopyTo(combined, aes.IV.Length);
        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string cipherText)
    {
        var combined = Convert.FromBase64String(cipherText);
        using var aes = Aes.Create();
        aes.Key = _key;
        var iv = combined[..16];
        var cipher = combined[16..];
        aes.IV = iv;
        using var decryptor = aes.CreateDecryptor();
        var plain = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
        return Encoding.UTF8.GetString(plain);
    }

    public string Hash(string plainText)
    {
        // Deterministic SHA-256 for lookup — same input always yields same output
        // Never log this result (LOG-04)
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainText));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
