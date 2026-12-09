using System.Text.Json.Serialization;

namespace IssueTracker.Contracts.Auth;

public sealed record LoginResponse(
    string Token,
    UserResponse User);
