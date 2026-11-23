using IssueTracker.Application.Projects.Commands.CreateProject;
using IssueTracker.Application.Projects.Commands.DeleteProject;
using IssueTracker.Application.Projects.Commands.UpdateProject;
using IssueTracker.Application.Projects.Queries.GetProjectById;
using IssueTracker.Application.Projects.Queries.GetProjects;
using IssueTracker.Contracts.Projects;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class ProjectsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjects(
        [FromServices] IQueryHandler<IReadOnlyList<ProjectResponse>, GetProjectsQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new GetProjectsQuery(userId), cancellationToken);

        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectById(
        Guid id,
        [FromServices] IQueryHandler<ProjectResponse, GetProjectByIdQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new GetProjectByIdQuery(userId, id), cancellationToken);

        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectRequest request,
        [FromServices] ICommandHandler<ProjectResponse, CreateProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var command = new CreateProjectCommand(userId, request.Name, request.Key, request.Description);
        var result = await handler.Handle(command, cancellationToken);

        return result.IsFailure
            ? FromError(result.Error)
            : CreatedAtAction(nameof(GetProjectById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProject(
        Guid id,
        [FromBody] UpdateProjectRequest request,
        [FromServices] ICommandHandler<ProjectResponse, UpdateProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var command = new UpdateProjectCommand(userId, id, request.Name, request.Key, request.Description);
        var result = await handler.Handle(command, cancellationToken);

        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteProject(
        Guid id,
        [FromServices] ICommandHandler<Guid, DeleteProjectCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new DeleteProjectCommand(userId, id), cancellationToken);

        return result.IsFailure ? FromError(result.Error) : NoContent();
    }

    private UserId? GetActorId()
    {
        var subject = User.FindFirst("sub")?.Value;
        var session = User.FindFirst("session")?.Value;

        if (string.IsNullOrWhiteSpace(session) || !Guid.TryParse(subject, out var guid))
        {
            return null;
        }

        var userId = UserId.Create(guid);

        return userId.IsSuccess ? userId.Value : null;
    }

    private ObjectResult FromError(Error error) =>
        error.Type switch
        {
            ErrorType.VALIDATION => BadRequest(error),
            ErrorType.CONFLICT => Conflict(error),
            ErrorType.NOT_FOUND => NotFound(error),
            ErrorType.UNAUTHORIZED => Unauthorized(error),
            ErrorType.FORBIDDEN => StatusCode(StatusCodes.Status403Forbidden, error),
            _ => throw new InvalidOperationException($"Неожиданный тип ошибки: {error.Type}")
        };
}
