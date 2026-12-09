using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _dbContext;

    public ProjectRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ProjectMembership>> ListForUserAsync(
        UserId userId,
        CancellationToken cancellationToken)
    {
        var items = await (
            from member in _dbContext.Set<ProjectMemberRow>().AsNoTracking()
            join project in _dbContext.Set<ProjectRow>().AsNoTracking()
                on member.ProjectId equals project.Id
            where member.UserId == userId && member.IsActive
            select new
            {
                project.Id,
                project.Name,
                project.Key,
                project.Description,
                member.Roles
            })
            .ToListAsync(cancellationToken);

        return items
            .Select(x => new ProjectMembership(
                new ProjectData(x.Id, x.Name, x.Key, x.Description),
                x.Roles))
            .ToList();
    }

    public async Task<ProjectMembership?> GetForUserAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken)
    {
        var item = await (
            from member in _dbContext.Set<ProjectMemberRow>().AsNoTracking()
            join project in _dbContext.Set<ProjectRow>().AsNoTracking()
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

    public async Task<ProjectMembership?> GetForUpdateAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken)
    {
        var item = await (
            from member in _dbContext.Set<ProjectMemberRow>()
            join project in _dbContext.Set<ProjectRow>()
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

    public void Add(ProjectData project, UserId managerId)
    {
        var projectRow = new ProjectRow
        {
            Id = project.Id,
            Name = project.Name,
            Key = project.Key,
            Description = project.Description,
            LastBugNumber = 0
        };

        var memberRow = new ProjectMemberRow
        {
            ProjectId = project.Id,
            UserId = managerId,
            Roles = [ProjectMembership.ManagerRole],
            IsActive = true
        };

        _dbContext.Set<ProjectRow>().Add(projectRow);
        _dbContext.Set<ProjectMemberRow>().Add(memberRow);
    }

    public void Update(ProjectData project)
    {
        var tracked = _dbContext.Set<ProjectRow>().Local.FirstOrDefault(p => p.Id == project.Id);
        if (tracked is not null)
        {
            tracked.Name = project.Name;
            tracked.Key = project.Key;
            tracked.Description = project.Description;
            return;
        }

        var stub = new ProjectRow
        {
            Id = project.Id,
            Name = project.Name,
            Key = project.Key,
            Description = project.Description
        };

        _dbContext.Set<ProjectRow>().Attach(stub);
        var entry = _dbContext.Entry(stub);
        entry.Property(p => p.Name).IsModified = true;
        entry.Property(p => p.Key).IsModified = true;
        entry.Property(p => p.Description).IsModified = true;
    }

    public void Remove(Guid projectId)
    {
        var tracked = _dbContext.Set<ProjectRow>().Local.FirstOrDefault(p => p.Id == projectId);
        if (tracked is not null)
        {
            _dbContext.Set<ProjectRow>().Remove(tracked);
            return;
        }

        var stub = new ProjectRow { Id = projectId };
        _dbContext.Set<ProjectRow>().Attach(stub);
        _dbContext.Set<ProjectRow>().Remove(stub);
    }
    
    public async Task<IReadOnlyList<ProjectMemberInfo>> ListMembersAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var items = await (
                from member in _dbContext.Set<ProjectMemberRow>().AsNoTracking()
                join user in _dbContext.Users.AsNoTracking()
                    on member.UserId equals user.Id
                where member.ProjectId == projectId && member.IsActive
                select new
                {
                    UserId = user.Id.Value,
                    user.Name,
                    Email = user.Email.Value,
                    member.Roles,
                    member.IsActive
                })
            .ToListAsync(cancellationToken);

        return items
            .Select(x => new ProjectMemberInfo(x.UserId, x.Name, x.Email, x.Roles, x.IsActive))
            .ToArray();
    }

    public async Task UpsertMemberAsync(
        Guid projectId,
        UserId userId,
        IReadOnlyList<string> roles,
        CancellationToken cancellationToken)
    {
        var normalizedRoles = roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim().ToUpperInvariant())
            .Distinct()
            .ToArray();

        var existing = await _dbContext.Set<ProjectMemberRow>()
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId, cancellationToken);

        if (existing is not null)
        {
            existing.Roles = normalizedRoles;
            existing.IsActive = true;
        }
        else
        {
            _dbContext.Set<ProjectMemberRow>().Add(new ProjectMemberRow
            {
                ProjectId = projectId,
                UserId = userId,
                Roles = normalizedRoles,
                IsActive = true
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
