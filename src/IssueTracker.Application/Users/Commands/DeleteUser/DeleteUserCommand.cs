using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(
    Guid Id,
    Guid RequesterId) : ICommandValidation;