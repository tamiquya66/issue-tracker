namespace IssueTracker.Application.Services;

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}