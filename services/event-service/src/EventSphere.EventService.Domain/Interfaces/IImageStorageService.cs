namespace EventSphere.EventService.Domain.Interfaces;

/// <summary>
/// Abstraction for image storage.
/// In Sprint 2 this is backed by a mock implementation.
/// In Sprint 3+, plug in Azure Blob Storage without touching controllers or handlers.
/// </summary>
public interface IImageStorageService
{
    /// <summary>Uploads an image and returns the public URL.</summary>
    Task<string> UploadAsync(Stream imageStream, string fileName, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Deletes an image by its URL or blob name.</summary>
    Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default);

    /// <summary>Returns the full public URL for a given blob name.</summary>
    string GetUrl(string blobName);
}
