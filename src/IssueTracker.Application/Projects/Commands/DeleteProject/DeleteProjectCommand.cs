using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Commands.DeleteProject;

public sealed record DeleteProjectCommand(
    UserId UserId,
    Guid ProjectId) : ICommandValidation;
