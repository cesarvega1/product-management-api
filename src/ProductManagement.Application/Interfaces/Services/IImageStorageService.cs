namespace ProductManagement.Application.Interfaces.Services;

public interface IImageStorageService
{
    Task<string> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<Stream> DownloadAsync(
        string imageReference,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string imageReference,
        CancellationToken cancellationToken = default);
}