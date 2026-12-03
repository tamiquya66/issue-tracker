using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Comments.Commands.CreateComment;

public sealed record CreateCommentCommand(
    UserId UserId,
    Guid BugId,
    string? Text) : ICommandValidation;