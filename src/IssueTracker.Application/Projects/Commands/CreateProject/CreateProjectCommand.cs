using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Commands.CreateProject;

public sealed record CreateProjectCommand(
    UserId UserId,
    string Name,
    string Key,
    string? Description) : ICommandValidation;
