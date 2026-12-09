using IssueTracker.Application.Attachments;
using IssueTracker.Application.Attachments.Commands.UploadAttachment;
using IssueTracker.Application.Attachments.Queries.DownloadAttachment;
using IssueTracker.Application.Attachments.Queries.GetBugAttachments;
using IssueTracker.Application.Bugs.Queries.GetBugHistory;
using IssueTracker.Application.Comments.Commands.CreateComment;
using IssueTracker.Application.Comments.Queries.GetComments;
using IssueTracker.Contracts.Attachments;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Contracts.Comments;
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
public sealed class BugCollaborationController : ControllerBase
{
    private const long RequestLimitBytes = 11 * 1024 * 1024;

    [HttpGet("bugs/{bugId:guid}/comments")]
    [ProducesResponseType(typeof(IReadOnlyList<CommentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComments(
        Guid bugId,
        [FromServices] IQueryHandler<IReadOnlyList<CommentResponse>, GetCommentsQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(
            new GetCommentsQuery(userId, bugId),
            cancellationToken);

        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/comments")]
    [ProducesResponseType(typeof(CommentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateComment(
        Guid bugId,
        [FromBody] CreateCommentRequest request,
        [FromServices] ICommandHandler<CommentResponse, CreateCommentCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(
            new CreateCommentCommand(userId, bugId, request.Text),
            cancellationToken);

        return result.IsFailure
            ? FromError(result.Error)
            : CreatedAtAction(nameof(GetComments), new { bugId }, result.Value);
    }

    [HttpGet("bugs/{bugId:guid}/attachments")]
    [ProducesResponseType(typeof(IReadOnlyList<AttachmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBugAttachments(
        Guid bugId,
        [FromServices] IQueryHandler<IReadOnlyList<AttachmentResponse>, GetBugAttachmentsQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(new GetBugAttachmentsQuery(userId, bugId), cancellationToken);
        return result.IsFailure ? FromError(result.Error) : Ok(result.Value);
    }

    [HttpPost("bugs/{bugId:guid}/attachments")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(RequestLimitBytes)]
    [ProducesResponseType(typeof(AttachmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadAttachment(
        Guid bugId,
        IFormFile? file,
        [FromForm(Name = "comment_id")] Guid? commentId,
        [FromServices] ICommandHandler<AttachmentResponse, UploadAttachmentCommand> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        if (file is null)
        {
            return BadRequest(CommonErrors.Validation(
                "attachment.file.required",
                "Файл обязателен",
                "file"));
        }

        await using var content = file.OpenReadStream();

        var command = new UploadAttachmentCommand(
            userId,
            bugId,
            commentId,
            Path.GetFileName(file.FileName),
            file.Length,
            content);

        var result = await handler.Handle(command, cancellationToken);

        return result.IsFailure
            ? FromError(result.Error)
            : StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet("attachments/{attachmentId:guid}/download")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadAttachment(
        Guid attachmentId,
        [FromServices] IQueryHandler<AttachmentFile, DownloadAttachmentQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(
            new DownloadAttachmentQuery(userId, attachmentId),
            cancellationToken);

        if (result.IsFailure)
        {
            return FromError(result.Error);
        }

        var file = result.Value;

        return File(file.Content, file.MediaType, file.FileName);
    }

    [HttpGet("bugs/{bugId:guid}/history")]
    [ProducesResponseType(typeof(IReadOnlyList<BugHistoryEntryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHistory(
        Guid bugId,
        [FromQuery] string? type,
        [FromServices] IQueryHandler<IReadOnlyList<BugHistoryEntryResponse>, GetBugHistoryQuery> handler,
        CancellationToken cancellationToken)
    {
        if (GetActorId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await handler.Handle(
            new GetBugHistoryQuery(userId, bugId, type),
            cancellationToken);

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
            _ => throw new InvalidOperationException(
                $"Неожиданный тип ошибки: {error.Type}")
        };
}