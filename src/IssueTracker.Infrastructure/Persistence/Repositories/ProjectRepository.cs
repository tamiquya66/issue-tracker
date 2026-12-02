using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

internal sealed class ProjectRepository(AppDbContext dbContext) : IProjectRepository
{
    public async Task<IReadOnlyList<ProjectMembership>> ListForUserAsync(
        UserId userId, CancellationToken cancellationToken) =>
        await Memberships(userId).ToListAsync(cancellationToken);

    public Task<ProjectMembership?> GetForUserAsync(
        Guid projectId, UserId userId, CancellationToken cancellationToken) =>
        Memberships(userId, projectId).SingleOrDefaultAsync(cancellationToken);

    public async Task<ProjectMembership?> GetForUpdateAsync(
        Guid projectId, UserId userId, CancellationToken cancellationToken)
    {
        var members = await dbContext.ProjectMembers.FromSqlInterpolated($"""
            SELECT member.*
            FROM project_members AS member
            JOIN projects AS project ON project.id = member.project_id
            JOIN users AS actor ON actor.id = member.user_id
            WHERE member.project_id = {projectId} AND member.user_id = {userId.Value}
                AND member.is_active AND actor.is_active
            FOR UPDATE OF project, member
            """).AsNoTracking().ToListAsync(cancellationToken);

        var member = members.SingleOrDefault();
        if (member is null)
        {
            return null;
        }

        var project = await dbContext.Projects.SingleAsync(row => row.Id == projectId, cancellationToken);
        return new ProjectMembership(new ProjectData(project.Id, project.Name, project.Key, project.Description), member.Roles);
    }

    public void Add(ProjectData project, UserId managerId)
    {
        dbContext.Projects.Add(new ProjectRow
        {
            Id = project.Id,
            Name = project.Name,
            Key = project.Key,
            Description = project.Description
        });
        dbContext.ProjectMembers.Add(new ProjectMemberRow
        {
            ProjectId = project.Id,
            UserId = managerId,
            Roles = [ProjectMembership.ManagerRole]
        });
    }

    public void Update(ProjectData project)
    {
        var row = dbContext.Projects.Local.SingleOrDefault(row => row.Id == project.Id);
        if (row is null)
        {
            row = new ProjectRow { Id = project.Id };
            var entry = dbContext.Projects.Attach(row);
            entry.Property(item => item.Name).IsModified = true;
            entry.Property(item => item.Key).IsModified = true;
            entry.Property(item => item.Description).IsModified = true;
        }

        row.Name = project.Name;
        row.Key = project.Key;
        row.Description = project.Description;
    }

    public void Remove(Guid projectId)
    {
        var project = dbContext.Projects.Local.SingleOrDefault(row => row.Id == projectId)
                      ?? new ProjectRow { Id = projectId };
        dbContext.Projects.Remove(project);
    }

    private IQueryable<ProjectMembership> Memberships(UserId userId, Guid? projectId = null) =>
        from member in dbContext.ProjectMembers.AsNoTracking()
        join project in dbContext.Projects on member.ProjectId equals project.Id
        join actor in dbContext.Users on member.UserId equals actor.Id
        where member.UserId == userId && member.IsActive && actor.IsActive
            && (projectId == null || member.ProjectId == projectId)
        orderby project.Name, project.Id
        select new ProjectMembership(
            new ProjectData(project.Id, project.Name, project.Key, project.Description),
            member.Roles);
}
