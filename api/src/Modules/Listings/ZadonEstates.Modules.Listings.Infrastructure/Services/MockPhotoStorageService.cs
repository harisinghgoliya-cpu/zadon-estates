using ZadonEstates.Modules.Listings.Application.Abstractions;

namespace ZadonEstates.Modules.Listings.Infrastructure.Services;

/// <summary>
/// Development-only photo storage that writes to /tmp/zadon-photos/.
/// Replace with Azure Blob Storage implementation for production.
/// GEN-SEC-04: signed URLs — here we return a fake URL that expiry is simulated.
/// </summary>
internal sealed class MockPhotoStorageService : IPhotoStorageService
{
    private static readonly string BasePath = Path.Combine(Path.GetTempPath(), "zadon-photos");

    public async Task<string> UploadPhotoAsync(Stream content, string contentType, Guid listingId, CancellationToken ct = default)
    {
        var dir = Path.Combine(BasePath, listingId.ToString());
        Directory.CreateDirectory(dir);

        var ext = contentType switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => ".bin",
        };

        var fileName = $"{Guid.CreateVersion7()}{ext}";
        var filePath = Path.Combine(dir, fileName);

        await using var file = File.Create(filePath);
        await content.CopyToAsync(file, ct);

        // Return a path relative to the base, not the full OS path
        return $"listings/{listingId}/{fileName}";
    }

    public Task<string> GetSignedUrlAsync(string blobPath, CancellationToken ct = default)
    {
        // Fake signed URL — in production this would be an Azure SAS token (5 min expiry)
        var expiry = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds();
        return Task.FromResult($"http://localhost:5001/dev-photos/{blobPath}?sig=mock&exp={expiry}");
    }

    public Task DeletePhotoAsync(string blobPath, CancellationToken ct = default)
    {
        var filePath = Path.Combine(BasePath, blobPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }
}
