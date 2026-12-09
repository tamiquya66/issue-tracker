using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Invitations;
using IssueTracker.Domain.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Route("api/invitations")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class InvitationsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<InvitationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyInvitations(
        [FromServices] IProjectInvitationRepository invitationRepository,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } currentUserId)
        {
            return Unauthorized();
        }

        var invitations = await invitationRepository.ListPendingForUserAsync(currentUserId, cancellationToken);
        return Ok(invitations);
    }

    [HttpPost("{invitationId:guid}/accept")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AcceptInvitation(
        Guid invitationId,
        [FromServices] IProjectInvitationRepository invitationRepository,
        [FromServices] IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } currentUserId)
        {
            return Unauthorized();
        }

        var result = await invitationRepository.AcceptAsync(
            invitationId,
            currentUserId,
            dateTimeProvider.UtcNow,
            cancellationToken);

        return result switch
        {
            InvitationActionResult.Success => NoContent(),
            InvitationActionResult.NotFound => NotFound(),
            InvitationActionResult.AlreadyProcessed => Conflict("Приглашение уже было обработано."),
            _ => BadRequest()
        };
    }

    [HttpPost("{invitationId:guid}/decline")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeclineInvitation(
        Guid invitationId,
        [FromServices] IProjectInvitationRepository invitationRepository,
        [FromServices] IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } currentUserId)
        {
            return Unauthorized();
        }

        var result = await invitationRepository.DeclineAsync(
            invitationId,
            currentUserId,
            dateTimeProvider.UtcNow,
            cancellationToken);

        return result switch
        {
            InvitationActionResult.Success => NoContent(),
            InvitationActionResult.NotFound => NotFound(),
            InvitationActionResult.AlreadyProcessed => Conflict("Приглашение уже было обработано."),
            _ => BadRequest()
        };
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
}
