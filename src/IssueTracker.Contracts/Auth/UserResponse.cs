using System.Text.Json.Serialization;

namespace IssueTracker.Contracts.Auth;

public sealed record UserResponse(
    Guid Id,
    string Email,
    string Name,
    string Role);