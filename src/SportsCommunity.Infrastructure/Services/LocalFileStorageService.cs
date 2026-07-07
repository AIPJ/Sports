using SportsCommunity.Application.Common.Interfaces;

namespace SportsCommunity.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _webRoot;

    public LocalFileStorageService()
    {
        _webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    }

    public async Task<string> SaveKycDocumentAsync(
        Guid userId,
        string documentType,
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var ext = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(ext))
            ext = ".jpg";

        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
        if (!allowed.Contains(ext.ToLowerInvariant()))
            throw new InvalidOperationException("Only JPG, PNG, WEBP, or PDF files are allowed.");

        var uploadsDir = Path.Combine(_webRoot, "uploads", "kyc", userId.ToString());
        Directory.CreateDirectory(uploadsDir);

        var safeName = $"{documentType}_{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
        var fullPath = Path.Combine(uploadsDir, safeName);

        await using var fs = File.Create(fullPath);
        await fileStream.CopyToAsync(fs, cancellationToken);

        return $"/uploads/kyc/{userId}/{safeName}";
    }
}
