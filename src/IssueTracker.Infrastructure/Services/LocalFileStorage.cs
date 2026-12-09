using IssueTracker.Application.Services;

namespace IssueTracker.Infrastructure.Services;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;

    public LocalFileStorage()
    {
        _basePath = Path.Combine(AppContext.BaseDirectory, "uploads");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> PutAsync(
        Stream content,
        CancellationToken cancellationToken)
    {
        var key = Guid.NewGuid().ToString("N");
        var filePath = Path.Combine(_basePath, key);

        await using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return key;
    }

    public Task<Stream?> GetAsync(
        string key,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Защита от path traversal
        var safeFileName = Path.GetFileName(key);
        var filePath = Path.Combine(_basePath, safeFileName);

        if (!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = File.OpenRead(filePath);
        return Task.FromResult<Stream?>(stream);
    }
}