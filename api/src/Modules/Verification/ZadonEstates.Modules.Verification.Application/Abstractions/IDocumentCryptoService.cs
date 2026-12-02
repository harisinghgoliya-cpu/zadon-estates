namespace ZadonEstates.Modules.Verification.Application.Abstractions;

// VER-R02, VER-R03: column-level AES-256 for Aadhaar DigiLocker ref and PAN
// Never log plaintext, ciphertext, or hash values (LOG-04)
public interface IDocumentCryptoService
{
    string Encrypt(string plainText);   // AES-256
    string Decrypt(string cipherText);
    string Hash(string plainText);      // SHA-256 for deterministic lookup
}
