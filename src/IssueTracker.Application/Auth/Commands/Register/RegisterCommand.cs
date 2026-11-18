using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Auth.Commands.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string Name) : ICommandValidation;