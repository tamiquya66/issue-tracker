using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(
    Guid Id,
    Guid RequesterId,
    string Email,
    string Name) : ICommandValidation;