namespace IssueTracker.Domain.Softwares;

public class Software
{
    public Guid Id { get; private set; }
    public Guid ProjectId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? RepositoryUrl { get; private set; }
    public string? Environment { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<SoftwareVersion> _versions = new();
    public IReadOnlyCollection<SoftwareVersion> Versions => _versions.AsReadOnly();

    private Software() { }

    public Software(
        Guid projectId,
        string name,
        string? description,
        string? repositoryUrl,
        string? environment)
    {
        Id = Guid.NewGuid();
        ProjectId = projectId;
        Name = name;
        Description = description;
        RepositoryUrl = repositoryUrl;
        Environment = environment;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string? description,
        string? repositoryUrl,
        string? environment)
    {
        Name = name;
        Description = description;
        RepositoryUrl = repositoryUrl;
        Environment = environment;
    }

    public SoftwareVersion AddVersion(string versionNumber, DateTime? plannedReleaseDate)
    {
        var version = new SoftwareVersion(Id, versionNumber, plannedReleaseDate);
        _versions.Add(version);
        return version;
    }
}