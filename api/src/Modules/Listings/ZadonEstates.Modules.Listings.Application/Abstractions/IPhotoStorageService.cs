namespace ZadonEstates.Modules.Listings.Application.Abstractions;

public interface IPhotoStorageService
{
    /// <summary>Returns the blob path (not URL) after upload.</summary>
    Task<string> UploadPhotoAsync(Stream content, string contentType, Guid listingId, CancellationToken ct = default);

    /// <summary>Signed URL valid for 5 minutes (GEN-SEC-04).</summary>
    Task<string> GetSignedUrlAsync(string blobPath, CancellationToken ct = default);

    Task DeletePhotoAsync(string blobPath, CancellationToken ct = default);
}
