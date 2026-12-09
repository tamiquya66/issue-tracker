using IssueTracker.Application.Bugs.Commands.CreateBug;
using IssueTracker.Application.Bugs.Commands.TransitionBug;
using IssueTracker.Application.Bugs.Commands.UpdateBug;
using IssueTracker.Application.Bugs.Queries.GetBugById;
using IssueTracker.Application.Bugs.Queries.GetBugs;
using IssueTracker.Application.Bugs.Queries.GetSimilarBugs;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class BugsController : ControllerBase
{
    [HttpGet("projects/{projectId:guid}/bugs")]
    [ProducesResponseType(typeof(GetBugsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBugs(
        Guid projectId,
        [FromServices] IQueryHandler<GetBugsResponse, GetBugsQuery> handler,
        CancellationToken cancellationToken,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] string? filter = null,
        [FromQuery(Name = "software_id")] Guid? softwareId = null,
        [FromQuery] int page = 1,
        [FromQuery(Name = "page_size")] int pageSize = 20)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var query = new GetBugsQuery(userId, projectId, status, search, filter, softwareId, page, pageSize);
        var result = await handler.Handle(query, cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpGet("projects/{projectId:guid}/bugs/similar")]
    [ProducesResponseType(typeof(IReadOnlyList<BugSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSimilarBugs(
        Guid projectId,
        [FromQuery] string? title,
        [FromServices] IQueryHandler<IReadOnlyList<BugSummaryResponse>, GetSimilarBugsQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new GetSimilarBugsQuery(userId, projectId, title), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("projects/{projectId:guid}/bugs")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateBug(
        Guid projectId,
        [FromBody] BugReportRequest request,
        [FromServices] ICommandHandler<BugResponse, CreateBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new CreateBugCommand(userId, projectId, request), cancellationToken);
        return result.IsFailure
            ? FromError(result.Error)
            : CreatedAtAction(nameof(GetBugById), new { bugId = result.Value.Id }, result.Value);
    }

    [HttpGet("bugs/{bugId:guid}")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBugById(
        Guid bugId,
        [FromServices] IQueryHandler<BugResponse, GetBugByIdQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new GetBugByIdQuery(userId, bugId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPut("bugs/{bugId:guid}")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateBug(
        Guid bugId,
        [FromBody] BugReportRequest request,
        [FromServices] ICommandHandler<BugResponse, UpdateBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new UpdateBugCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }
    
        [HttpPost("bugs/{bugId:guid}/start-review")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> StartReview(
        Guid bugId,
        [FromServices] ICommandHandler<BugResponse, StartReviewBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new StartReviewBugCommand(userId, bugId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/plan")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PlanBug(
        Guid bugId,
        [FromBody] PlanBugRequest request,
        [FromServices] ICommandHandler<BugResponse, PlanBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new PlanBugCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/reject")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RejectBug(
        Guid bugId,
        [FromBody] RejectBugRequest request,
        [FromServices] ICommandHandler<BugResponse, RejectBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new RejectBugCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/request-clarification")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RequestClarification(
        Guid bugId,
        [FromBody] RequestClarificationRequest request,
        [FromServices] ICommandHandler<BugResponse, RequestClarificationBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new RequestClarificationBugCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/answer-clarification")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AnswerClarification(
        Guid bugId,
        [FromBody] AnswerClarificationRequest request,
        [FromServices] ICommandHandler<BugResponse, AnswerClarificationBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new AnswerClarificationBugCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/take")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> TakeBug(
        Guid bugId,
        [FromServices] ICommandHandler<BugResponse, TakeBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new TakeBugCommand(userId, bugId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/mark-fixed")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MarkBugFixed(
        Guid bugId,
        [FromBody] MarkBugFixedRequest request,
        [FromServices] ICommandHandler<BugResponse, MarkBugFixedCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new MarkBugFixedCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/close")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CloseBug(
        Guid bugId,
        [FromServices] ICommandHandler<BugResponse, CloseBugCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new CloseBugCommand(userId, bugId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/return-for-rework")]
    [ProducesResponseType(typeof(BugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReturnBugForRework(
        Guid bugId,
        [FromBody] ReturnBugForReworkRequest request,
        [FromServices] ICommandHandler<BugResponse, ReturnBugForReworkCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId) return Unauthorized();
        var result = await handler.Handle(new ReturnBugForReworkCommand(userId, bugId, request), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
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
