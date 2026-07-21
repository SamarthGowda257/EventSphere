using EventSphere.EventService.Domain.Interfaces;

namespace EventSphere.EventService.Infrastructure.Storage;

public sealed class MockImageStorageService : IImageStorageService
{
    public Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default)
    {
        // Mock deletion — do nothing
        return Task.CompletedTask;
    }

    public string GetUrl(string blobName)
    {
        return $"https://mockstorage.eventsphere.com/images/{blobName}";
    }

    public Task<string> UploadAsync(Stream imageStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        // Mock upload — return a realistic looking URL without actually storing anything
        var randomId = Guid.NewGuid().ToString("N")[..8];
        return Task.FromResult($"https://mockstorage.eventsphere.com/images/{randomId}_{fileName}");
    }
}
