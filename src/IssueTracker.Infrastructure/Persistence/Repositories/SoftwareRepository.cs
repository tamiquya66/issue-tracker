using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Softwares;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public class SoftwareRepository : ISoftwareRepository
{
    private readonly AppDbContext _dbContext;

    public SoftwareRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Software?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<Software>()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Software?> GetByIdWithVersionsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<Software>()
            .Include(s => s.Versions)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<List<SoftwareListProjection>> GetListByProjectIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<Software>()
            .Where(s => s.ProjectId == projectId)
            .Select(s => new SoftwareListProjection(
                s.Id,
                s.Name,
                s.RepositoryUrl,
                s.Versions.Count,
                // ТУТ НУЖНА ТАБЛИЦА багов/задач!!!! Зглушечка:
                // _dbContext.Issues.Count(i => i.SoftwareId == s.Id && i.Status != IssueStatus.Closed)
                0))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Software software, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<Software>().AddAsync(software, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public void Update(Software software)
    {
        _dbContext.Set<Software>().Update(software);
        _dbContext.SaveChanges();
    }

    public async Task<SoftwareVersion?> GetVersionByIdAsync(Guid versionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<SoftwareVersion>()
            .FirstOrDefaultAsync(v => v.Id == versionId, cancellationToken);
    }

    public async Task<List<SoftwareVersion>> GetVersionsBySoftwareIdAsync(
        Guid softwareId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<SoftwareVersion>()
            .Where(v => v.SoftwareId == softwareId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddVersionAsync(SoftwareVersion version, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<SoftwareVersion>().AddAsync(version, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateVersionAsync(SoftwareVersion version, CancellationToken cancellationToken)
    {
        var entry = _dbContext.Entry(version);
        entry.Property(v => v.VersionNumber).IsModified = true;
        entry.Property(v => v.PlannedReleaseDate).IsModified = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> TryReleaseVersionAsync(
        Guid versionId, DateTime releasedAt, CancellationToken cancellationToken)
    {
        var updated = await _dbContext.Set<SoftwareVersion>()
            .Where(version => version.Id == versionId && version.ReleasedAt == null)
            .ExecuteUpdateAsync(
                changes => changes.SetProperty(version => version.ReleasedAt, releasedAt),
                cancellationToken);

        return updated == 1;
    }
}
