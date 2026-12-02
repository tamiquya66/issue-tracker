using System.Security.Claims;
using IssueTracker.Application.Softwares.Commands.AddVersion;
using IssueTracker.Application.Softwares.Commands.CreateSoftware;
using IssueTracker.Application.Softwares.Commands.ReleaseVersion;
using IssueTracker.Application.Softwares.Commands.UpdateSoftware;
using IssueTracker.Application.Software.Commands.UpdateVersion;
using IssueTracker.Application.Software.Queries.GetProjectSoftware;
using IssueTracker.Application.Software.Queries.GetSoftwareById;
using IssueTracker.Application.Software.Queries.GetSoftwareVersions;
using IssueTracker.Contracts.Softwares;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Authorize]
public class SoftwareController : ControllerBase
{
    private readonly ISender _sender;

    public SoftwareController(ISender sender)
    {
        _sender = sender;
    }

    private Guid GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(idClaim, out var userId) ? userId : Guid.Empty;
    }

    // 1. GET /projects/{projectId}/software (Кто: Все)
    [HttpGet("projects/{projectId:guid}/software")]
    [ProducesResponseType(typeof(List<SoftwareListItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjectSoftware(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProjectSoftwareQuery(projectId), cancellationToken);
        return Ok(result);
    }

    // 2. POST /projects/{projectId}/software (Кто: М)
    [HttpPost("projects/{projectId:guid}/software")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSoftware(
        Guid projectId,
        [FromBody] CreateSoftwareRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateSoftwareCommand(
            projectId,
            GetCurrentUserId(),
            request.Name,
            request.Description,
            request.RepositoryUrl,
            request.Environment,
            request.Versions?.Select(v => new InitialVersionItem(v.VersionNumber, v.PlannedReleaseDate)).ToList());

        var softwareId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetSoftwareById), new { softwareId }, new { id = softwareId });
    }

    // 3. GET /software/{softwareId} (Кто: Все)
    [HttpGet("software/{softwareId:guid}")]
    [ProducesResponseType(typeof(SoftwareDetailsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSoftwareById(
        Guid softwareId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSoftwareByIdQuery(softwareId), cancellationToken);
        return Ok(result);
    }

    // 4. PUT /software/{softwareId} (Кто: М)
    [HttpPut("software/{softwareId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateSoftware(
        Guid softwareId,
        [FromBody] UpdateSoftwareRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSoftwareCommand(
            softwareId,
            GetCurrentUserId(),
            request.Name,
            request.Description,
            request.RepositoryUrl,
            request.Environment);

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    // 5. GET /software/{softwareId}/versions (Кто: Все)
    [HttpGet("software/{softwareId:guid}/versions")]
    [ProducesResponseType(typeof(List<VersionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSoftwareVersions(
        Guid softwareId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSoftwareVersionsQuery(softwareId), cancellationToken);
        return Ok(result);
    }

    // 6. POST /software/{softwareId}/versions (Кто: М)
    [HttpPost("software/{softwareId:guid}/versions")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddVersion(
        Guid softwareId,
        [FromBody] AddVersionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddVersionCommand(
            softwareId,
            GetCurrentUserId(),
            request.VersionNumber,
            request.PlannedReleaseDate);

        var versionId = await _sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new { id = versionId });
    }

    // 7. PUT /versions/{versionId} (Кто: М)
    [HttpPut("versions/{versionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateVersion(
        Guid versionId,
        [FromBody] UpdateVersionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateVersionCommand(
            versionId,
            GetCurrentUserId(),
            request.VersionNumber,
            request.PlannedReleaseDate);

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    // 8. POST /versions/{versionId}/release (Кто: М)
    [HttpPost("versions/{versionId:guid}/release")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReleaseVersion(
        Guid versionId,
        CancellationToken cancellationToken)
    {
        var command = new ReleaseVersionCommand(versionId, GetCurrentUserId());
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }
}
