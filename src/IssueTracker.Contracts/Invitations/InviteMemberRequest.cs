namespace IssueTracker.Contracts.Invitations;

public sealed record InviteMemberRequest(
    string Email,
    IReadOnlyList<string> Roles);