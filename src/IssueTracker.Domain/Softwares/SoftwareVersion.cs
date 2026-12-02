namespace IssueTracker.Domain.Softwares;

public class SoftwareVersion
{
    public Guid Id { get; private set; }
    public Guid SoftwareId { get; private set; }
    public string VersionNumber { get; private set; } = string.Empty;
    public DateTime? PlannedReleaseDate { get; private set; }
    public DateTime? ReleasedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool IsReleased => ReleasedAt.HasValue;

    private SoftwareVersion() { }

    public SoftwareVersion(Guid softwareId, string versionNumber, DateTime? plannedReleaseDate)
    {
        Id = Guid.NewGuid();
        SoftwareId = softwareId;
        VersionNumber = versionNumber;
        PlannedReleaseDate = plannedReleaseDate;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string versionNumber, DateTime? plannedReleaseDate)
    {
        VersionNumber = versionNumber;
        PlannedReleaseDate = plannedReleaseDate;
    }

    public void Release(DateTime? releaseDate = null)
    {
        if (ReleasedAt.HasValue)
            return;

        ReleasedAt = releaseDate ?? DateTime.UtcNow;
    }
}