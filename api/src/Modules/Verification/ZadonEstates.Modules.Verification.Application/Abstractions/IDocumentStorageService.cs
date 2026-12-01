namespace ZadonEstates.Modules.Verification.Application.Abstractions;

// VER-R07: documents stored in Azure Blob (private); served only via 5-min signed URLs
// Never return blob URLs directly in API responses.
public interface IDocumentStorageService
{
    /// <summary>
    /// Uploads content and returns a blob key (not a URL). — VER-R07
    /// </summary>
    Task<string> UploadAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);

    /// <summary>
    /// Returns a signed URL valid for the given duration (5 min max per VER-R07/GEN-SEC-04).
    /// Never log the returned URL (LOG-04).
    /// </summary>
    Task<Uri> GetSignedUrlAsync(string blobKey, TimeSpan validity, CancellationToken ct = default);
}
