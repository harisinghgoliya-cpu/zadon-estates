using ZadonEstates.Modules.Verification.Application.Abstractions;

namespace ZadonEstates.Modules.Verification.Infrastructure.Services;

/// <summary>
/// Development-only document storage that writes to a local temp path and returns a fake blob key.
/// Replace with Azure Blob Storage implementation for production.
/// VER-R07: returns blob key (not URL); signed URL generation is simulated.
/// </summary>
internal sealed class MockDocumentStorageService : IDocumentStorageService
{
    private static readonly string BasePath = Path.Combine(Path.GetTempPath(), "zadon-kyc-docs");

    public async Task<string> UploadAsync(Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        // fileName is already a relative path like "kyc/<userId>/aadhaar/file.pdf"
        var fullPath = Path.Combine(BasePath, fileName.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, ct);

        // Return a stable blob key (not a URL) — VER-R07
        return fileName;
    }

    public Task<Uri> GetSignedUrlAsync(string blobKey, TimeSpan validity, CancellationToken ct = default)
    {
        // Fake signed URL — in production this would be an Azure SAS token with 5-min expiry
        var expiry = DateTimeOffset.UtcNow.Add(validity).ToUnixTimeSeconds();
        var url = $"http://localhost:5001/dev-kyc-docs/{blobKey}?sig=mock&exp={expiry}";
        return Task.FromResult(new Uri(url));
    }
}
