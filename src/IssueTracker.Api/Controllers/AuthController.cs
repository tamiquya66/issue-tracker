using IssueTracker.Application.Auth.Commands.Login;
using IssueTracker.Application.Auth.Commands.Register;
using IssueTracker.Application.Auth.Queries.GetCurrentUser;
using IssueTracker.Contracts.Auth;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        [FromServices] ICommandHandler<RegisterResponse, RegisterCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(
            request.Email,
            request.Password,
            request.Name);

        var result = await handler.Handle(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.VALIDATION => BadRequest(result.Error),
                ErrorType.CONFLICT => Conflict(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return Ok(result.Value);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        [FromServices] ICommandHandler<LoginResponse, LoginCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password);

        var result = await handler.Handle(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.VALIDATION => BadRequest(result.Error),
                ErrorType.UNAUTHORIZED => Unauthorized(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return Ok(result.Value);
    }

    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(
        [FromServices] IQueryHandler<UserResponse, GetCurrentUserQuery> handler,
        CancellationToken cancellationToken)
    {
        var subject = User.FindFirst("sub")?.Value;
        var session = User.FindFirst("session")?.Value;

        if (string.IsNullOrWhiteSpace(session) ||
            !Guid.TryParse(subject, out var guid))
        {
            return Unauthorized();
        }

        var userIdResult = UserId.Create(guid);

        if (userIdResult.IsFailure)
        {
            return Unauthorized();
        }

        var query = new GetCurrentUserQuery(userIdResult.Value);

        var result = await handler.Handle(
            query,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                ErrorType.UNAUTHORIZED => Unauthorized(result.Error),
                _ => throw new InvalidOperationException(
                    $"Неожиданный тип ошибки: {result.Error.Type}")
            };
        }

        return Ok(result.Value);
    }
}
