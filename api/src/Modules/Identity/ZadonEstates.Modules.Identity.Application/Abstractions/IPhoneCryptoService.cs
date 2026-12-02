namespace ZadonEstates.Modules.Identity.Application.Abstractions;

// GEN-SEC-05: phone encrypted at column level + hashed for deterministic lookups
// Never log the raw phone, the hash, or the encrypted value (LOG-04)
public interface IPhoneCryptoService
{
    string Encrypt(string phoneE164);
    string Decrypt(string encrypted);

    // Deterministic SHA-256 for lookup — same input always yields same output
    string Hash(string phoneE164);
}
