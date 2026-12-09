using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Softwares;
using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class BugProjectReader(AppDbContext dbContext) : IBugProjectReader
{
    public async Task<ProjectMembership?> GetMembershipAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken)
    {
        var item = await (
            from member in dbContext.Set<ProjectMemberRow>().AsNoTracking()
            join project in dbContext.Set<ProjectRow>().AsNoTracking()
                on member.ProjectId equals project.Id
            where member.ProjectId == projectId
                  && member.UserId == userId
                  && member.IsActive
            select new
            {
                project.Id,
                project.Name,
                project.Key,
                project.Description,
                member.Roles
            })
            .FirstOrDefaultAsync(cancellationToken);

        return item is null
            ? null
            : new ProjectMembership(
                new ProjectData(item.Id, item.Name, item.Key, item.Description),
                item.Roles);
    }

    public async Task<bool> ContainsSoftwareAsync(
        Guid projectId,
        Guid softwareId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Set<Software>()
            .AsNoTracking()
            .AnyAsync(s => s.Id == softwareId && s.ProjectId == projectId, cancellationToken);
    }

    public async Task<bool> ContainsVersionAsync(
        Guid softwareId,
        Guid versionId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Set<SoftwareVersion>()
            .AsNoTracking()
            .AnyAsync(v => v.Id == versionId && v.SoftwareId == softwareId, cancellationToken);
    }
}
