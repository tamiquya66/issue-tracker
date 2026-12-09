using IssueTracker.Contracts.Invitations;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public enum InvitationActionResult
{
    Success,
    NotFound,
    AlreadyProcessed
}

public interface IProjectInvitationRepository
{
    Task<IReadOnlyList<InvitationResponse>> ListPendingForUserAsync(
        UserId inviteeId,
        CancellationToken cancellationToken);

    Task<(InvitationResponse? Invitation, string? Error)> CreateAsync(
        Guid projectId,
        UserId inviterId,
        string inviteeEmail,
        IReadOnlyList<string> roles,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken);

    Task<InvitationActionResult> AcceptAsync(
        Guid invitationId,
        UserId inviteeId,
        DateTimeOffset respondedAt,
        CancellationToken cancellationToken);

    Task<InvitationActionResult> DeclineAsync(
        Guid invitationId,
        UserId inviteeId,
        DateTimeOffset respondedAt,
        CancellationToken cancellationToken);
}