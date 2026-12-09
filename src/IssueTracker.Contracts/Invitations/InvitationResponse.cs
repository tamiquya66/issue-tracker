namespace IssueTracker.Contracts.Invitations;

public sealed record InvitationResponse(
    Guid Id,
    Guid ProjectId,
    string ProjectName,
    string ProjectKey,
    string InviterName,
    IReadOnlyList<string> Roles,
    DateTimeOffset CreatedAt);