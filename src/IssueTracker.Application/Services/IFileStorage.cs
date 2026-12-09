namespace IssueTracker.Application.Services;

public interface IFileStorage
{
    Task<string> PutAsync(
        Stream content,
        CancellationToken cancellationToken);

    Task<Stream?> GetAsync(
        string key,
        CancellationToken cancellationToken);
}