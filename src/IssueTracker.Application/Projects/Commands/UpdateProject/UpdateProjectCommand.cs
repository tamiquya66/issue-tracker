using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Commands.UpdateProject;

public sealed record UpdateProjectCommand(
    UserId UserId,
    Guid ProjectId,
    string Name,
    string Key,
    string? Description) : ICommandValidation;
