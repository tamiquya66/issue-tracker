using IssueTracker.Domain.Softwares;

namespace IssueTracker.Application.Repositories;

public interface ISoftwareRepository
{
    Task<Domain.Softwares.Software?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Domain.Softwares.Software?> GetByIdWithVersionsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<SoftwareListProjection>> GetListByProjectIdAsync(Guid projectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(Domain.Softwares.Software software, CancellationToken cancellationToken = default);
    void Update(Domain.Softwares.Software software);

    Task<SoftwareVersion?> GetVersionByIdAsync(Guid versionId,
        CancellationToken cancellationToken = default);

    Task<List<SoftwareVersion>> GetVersionsBySoftwareIdAsync(Guid softwareId,
        CancellationToken cancellationToken = default);

    Task AddVersionAsync(SoftwareVersion version, CancellationToken cancellationToken = default);
    Task UpdateVersionAsync(SoftwareVersion version, CancellationToken cancellationToken);
    Task<bool> TryReleaseVersionAsync(Guid versionId, DateTime releasedAt, CancellationToken cancellationToken);
}

public record SoftwareListProjection(
    Guid Id,
    string Name,
    string? RepositoryUrl,
    int VersionsCount,
    int OpenBugsCount);