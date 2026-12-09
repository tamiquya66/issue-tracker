using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Invitations;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class ProjectInvitationRepository(AppDbContext dbContext) : IProjectInvitationRepository
{
    public async Task<IReadOnlyList<InvitationResponse>> ListPendingForUserAsync(
        UserId inviteeId,
        CancellationToken cancellationToken)
    {
        var items = await (
            from inv in dbContext.Set<ProjectInvitationRow>().AsNoTracking()
            join project in dbContext.Set<ProjectRow>().AsNoTracking()
                on inv.ProjectId equals project.Id
            join inviter in dbContext.Users.AsNoTracking()
                on inv.InviterId equals inviter.Id
            where inv.InviteeId == inviteeId && inv.Status == InvitationStatus.Pending
            orderby inv.CreatedAt descending
            select new
            {
                inv.Id,
                inv.ProjectId,
                ProjectName = project.Name,
                ProjectKey = project.Key,
                InviterName = inviter.Name,
                inv.Roles,
                inv.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return items
            .Select(x => new InvitationResponse(
                x.Id,
                x.ProjectId,
                x.ProjectName,
                x.ProjectKey,
                x.InviterName,
                x.Roles,
                x.CreatedAt))
            .ToArray();
    }

    public async Task<(InvitationResponse? Invitation, string? Error)> CreateAsync(
        Guid projectId,
        UserId inviterId,
        string inviteeEmail,
        IReadOnlyList<string> roles,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken)
    {
        
        var emailResult = Email.Create(inviteeEmail);
        if (emailResult.IsFailure)
        {
            return (null, emailResult.Error.Message);
        }

        var invitee = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == emailResult.Value && u.IsActive, cancellationToken);

        if (invitee is null)
        {
            return (null, "Активный пользователь с таким Email не найден.");
        }

        if (invitee.Id == inviterId)
        {
            return (null, "Нельзя отправить приглашение самому себе.");
        }

        var alreadyMember = await dbContext.Set<ProjectMemberRow>()
            .AsNoTracking()
            .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == invitee.Id && pm.IsActive, cancellationToken);

        if (alreadyMember)
        {
            return (null, "Пользователь уже является участником этого проекта.");
        }

        var alreadyInvited = await dbContext.Set<ProjectInvitationRow>()
            .AsNoTracking()
            .AnyAsync(i => i.ProjectId == projectId
                           && i.InviteeId == invitee.Id
                           && i.Status == InvitationStatus.Pending,
                cancellationToken);

        if (alreadyInvited)
        {
            return (null, "Пользователю уже отправлено активное приглашение в этот проект.");
        }

        var normalizedRoles = roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim().ToUpperInvariant())
            .Distinct()
            .ToArray();

        if (normalizedRoles.Length == 0)
        {
            normalizedRoles = ["DEVELOPER"];
        }

        var row = new ProjectInvitationRow
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            InviterId = inviterId,
            InviteeId = invitee.Id,
            Roles = normalizedRoles,
            Status = InvitationStatus.Pending,
            CreatedAt = createdAt
        };

        dbContext.Set<ProjectInvitationRow>().Add(row);
        await dbContext.SaveChangesAsync(cancellationToken);

        var project = await dbContext.Set<ProjectRow>()
            .AsNoTracking()
            .FirstAsync(p => p.Id == projectId, cancellationToken);

        var inviter = await dbContext.Users
            .AsNoTracking()
            .FirstAsync(u => u.Id == inviterId, cancellationToken);

        var response = new InvitationResponse(
            row.Id,
            project.Id,
            project.Name,
            project.Key,
            inviter.Name,
            row.Roles,
            row.CreatedAt);

        return (response, null);
    }

    public async Task<InvitationActionResult> AcceptAsync(
        Guid invitationId,
        UserId inviteeId,
        DateTimeOffset respondedAt,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var invitation = await dbContext.Set<ProjectInvitationRow>()
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.InviteeId == inviteeId, cancellationToken);

        if (invitation is null)
        {
            return InvitationActionResult.NotFound;
        }

        if (invitation.Status != InvitationStatus.Pending)
        {
            return InvitationActionResult.AlreadyProcessed;
        }

        invitation.Status = InvitationStatus.Accepted;
        invitation.RespondedAt = respondedAt;

        var existingMember = await dbContext.Set<ProjectMemberRow>()
            .FirstOrDefaultAsync(pm => pm.ProjectId == invitation.ProjectId && pm.UserId == inviteeId, cancellationToken);

        if (existingMember is not null)
        {
            existingMember.Roles = existingMember.Roles
                .Concat(invitation.Roles)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            existingMember.IsActive = true;
        }
        else
        {
            dbContext.Set<ProjectMemberRow>().Add(new ProjectMemberRow
            {
                ProjectId = invitation.ProjectId,
                UserId = inviteeId,
                Roles = invitation.Roles,
                IsActive = true
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return InvitationActionResult.Success;
    }

    public async Task<InvitationActionResult> DeclineAsync(
        Guid invitationId,
        UserId inviteeId,
        DateTimeOffset respondedAt,
        CancellationToken cancellationToken)
    {
        var invitation = await dbContext.Set<ProjectInvitationRow>()
            .FirstOrDefaultAsync(i => i.Id == invitationId && i.InviteeId == inviteeId, cancellationToken);

        if (invitation is null)
        {
            return InvitationActionResult.NotFound;
        }

        if (invitation.Status != InvitationStatus.Pending)
        {
            return InvitationActionResult.AlreadyProcessed;
        }

        invitation.Status = InvitationStatus.Declined;
        invitation.RespondedAt = respondedAt;

        await dbContext.SaveChangesAsync(cancellationToken);
        return InvitationActionResult.Success;
    }
}
