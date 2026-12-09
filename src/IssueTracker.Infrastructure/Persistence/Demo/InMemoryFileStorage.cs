using System.Collections.Concurrent;
using IssueTracker.Application.Services;

namespace IssueTracker.Infrastructure.Persistence.Demo;

internal sealed class InMemoryFileStorage : IFileStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _files = new();

    public async Task<string> PutAsync(
        Stream content,
        CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);

        var key = Guid.NewGuid().ToString("N");
        _files[key] = buffer.ToArray();

        return key;
    }

    public Task<Stream?> GetAsync(
        string key,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Stream? stream = _files.TryGetValue(key, out var bytes)
            ? new MemoryStream(bytes, writable: false)
            : null;

        return Task.FromResult(stream);
    }
}