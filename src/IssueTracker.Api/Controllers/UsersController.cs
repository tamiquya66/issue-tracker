using IssueTracker.Application.Users.Commands.DeleteUser;
using IssueTracker.Application.Users.Commands.UpdateUser;
using IssueTracker.Application.Users.Queries.GetUserById;
using IssueTracker.Application.Users.Queries.GetUsers;
using IssueTracker.Contracts.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public sealed class UsersController : ControllerBase
{
    [HttpGet("projects/{projectId:guid}/users")]
    [ProducesResponseType(typeof(GetUsersResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProject(
        [FromRoute] Guid projectId,
        [FromQuery] GetUsersRequest request,
        [FromServices] IQueryHandler<GetUsersResponse, GetUsersQuery> handler,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var requesterId))
        {
            return Unauthorized();
        }

        var query = new GetUsersQuery(
            requesterId,
            projectId,
            request.Page,
            request.Limit);

        var result = await handler.Handle(
            query,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.VALIDATION => BadRequest(result.Error),
                ErrorType.UNAUTHORIZED => Unauthorized(result.Error),
                ErrorType.NOT_FOUND => NotFound(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return Ok(result.Value);
    }

    [HttpGet("users/{id:guid}")]
    [ProducesResponseType(typeof(GetUserByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid id,
        [FromServices] IQueryHandler<GetUserByIdResponse, GetUserByIdQuery> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(
            new GetUserByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.VALIDATION => BadRequest(result.Error),
                ErrorType.NOT_FOUND => NotFound(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return Ok(result.Value);
    }

    [HttpPut("users/{id:guid}")]
    [ProducesResponseType(typeof(UpdateUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateUserRequest request,
        [FromServices] ICommandHandler<UpdateUserResponse, UpdateUserCommand> handler,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var requesterId))
        {
            return Unauthorized();
        }

        var command = new UpdateUserCommand(
            id,
            requesterId,
            request.Email,
            request.Name);

        var result = await handler.Handle(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.VALIDATION => BadRequest(result.Error),
                ErrorType.FORBIDDEN => StatusCode(
                    StatusCodes.Status403Forbidden,
                    result.Error),
                ErrorType.NOT_FOUND => NotFound(result.Error),
                ErrorType.CONFLICT => Conflict(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return Ok(result.Value);
    }

    [HttpDelete("users/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        [FromServices] ICommandHandler<bool, DeleteUserCommand> handler,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var requesterId))
        {
            return Unauthorized();
        }

        var command = new DeleteUserCommand(id, requesterId);

        var result = await handler.Handle(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.VALIDATION => BadRequest(result.Error),
                ErrorType.FORBIDDEN => StatusCode(
                    StatusCodes.Status403Forbidden,
                    result.Error),
                ErrorType.NOT_FOUND => NotFound(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return NoContent();
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        userId = Guid.Empty;

        var subject = User.FindFirst("sub")?.Value;
        var session = User.FindFirst("session")?.Value;

        return !string.IsNullOrWhiteSpace(session) &&
               Guid.TryParse(subject, out userId);
    }
}
