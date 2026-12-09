using System.Security.Claims;
using IssueTracker.Application.Software.Commands.ReleaseVersion;
using IssueTracker.Application.Software.Queries.GetProjectSoftware;
using IssueTracker.Application.Softwares.Commands.AddVersion;
using IssueTracker.Application.Softwares.Commands.CreateSoftware;
using IssueTracker.Application.Softwares.Commands.UpdateSoftware;
using IssueTracker.Application.Softwares.Commands.UpdateVersion;
using IssueTracker.Application.Softwares.Queries.GetSoftwareById;
using IssueTracker.Application.Softwares.Queries.GetSoftwareVersions;
using IssueTracker.Contracts.Softwares;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public class SoftwareController(ISender sender) : ControllerBase
{
    [HttpGet("projects/{projectId:guid}/software")]
    [ProducesResponseType(typeof(List<SoftwareListItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjectSoftware(Guid projectId, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await sender.Send(new GetProjectSoftwareQuery(projectId, userId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("projects/{projectId:guid}/software")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateSoftware(
        Guid projectId, [FromBody] CreateSoftwareRequest request, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var command = new CreateSoftwareCommand(
            projectId, userId, request.Name, request.Description, request.RepositoryUrl, request.Environment,
            request.Versions?.Select(version =>
                new InitialVersionItem(version.VersionNumber, version.PlannedReleaseDate)).ToList());

        var result = await sender.Send(command, cancellationToken);
        return result.IsFailure
            ? FromError(result.Error)
            : CreatedAtAction(nameof(GetSoftwareById), new { softwareId = result.Value }, new { id = result.Value });
    }

    [HttpGet("software/{softwareId:guid}")]
    [ProducesResponseType(typeof(SoftwareDetailsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSoftwareById(Guid softwareId, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await sender.Send(new GetSoftwareByIdQuery(softwareId, userId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPut("software/{softwareId:guid}")]
    [ProducesResponseType(typeof(SoftwareDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateSoftware(
        Guid softwareId, [FromBody] UpdateSoftwareRequest request, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var command = new UpdateSoftwareCommand(
            softwareId, userId, request.Name, request.Description, request.RepositoryUrl, request.Environment);
        var result = await sender.Send(command, cancellationToken);
        return result.IsFailure ? FromError(result.Error) : await GetSoftwareById(softwareId, cancellationToken);
    }

    [HttpGet("software/{softwareId:guid}/versions")]
    [ProducesResponseType(typeof(List<VersionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSoftwareVersions(Guid softwareId, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await sender.Send(new GetSoftwareVersionsQuery(softwareId, userId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("software/{softwareId:guid}/versions")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddVersion(
        Guid softwareId, [FromBody] AddVersionRequest request, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var command = new AddVersionCommand(softwareId, userId, request.VersionNumber, request.PlannedReleaseDate);
        var result = await sender.Send(command, cancellationToken);
        return result.IsFailure
            ? FromError(result.Error)
            : StatusCode(StatusCodes.Status201Created, new { id = result.Value });
    }

    [HttpPut("software/{softwareId:guid}/versions/{versionId:guid}")]
    [ProducesResponseType(typeof(VersionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateVersion(
        Guid softwareId, Guid versionId, [FromBody] UpdateVersionRequest request, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var command = new UpdateVersionCommand(
            softwareId, versionId, userId, request.VersionNumber, request.PlannedReleaseDate);
        var result = await sender.Send(command, cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("versions/{versionId:guid}/release")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReleaseVersion(Guid versionId, CancellationToken cancellationToken)
    {
        if (GetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await sender.Send(new ReleaseVersionCommand(versionId, userId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : NoContent();
    }

    private UserId? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(claim, out var id))
        {
            return null;
        }

        var result = UserId.Create(id);
        return result.IsSuccess ? result.Value : null;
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
