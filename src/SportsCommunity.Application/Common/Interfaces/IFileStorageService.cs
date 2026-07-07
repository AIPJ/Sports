namespace SportsCommunity.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveKycDocumentAsync(
        Guid userId,
        string documentType,
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default);
}
