using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Auth.Commands.Login;

public sealed record LoginCommand(
    string Email,
    string Password) : ICommandValidation;