using CSharpFunctionalExtensions;
using IssueTracker.Shared;

namespace IssueTracker.Domain.Users;

public sealed record UserRole
{
    public static UserRole User { get; } = new("USER");
    public static UserRole TeamMember { get; } = new("TEAM_MEMBER");
    public static UserRole Manager { get; } = new("MANAGER");
    public static UserRole Developer { get; } = new("DEVELOPER");
    public static UserRole Tester { get; } = new("TESTER");

    public string Value { get; }

    private UserRole(string value)
    {
        Value = value;
    }

    public static Result<UserRole, Error> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Required();
        }

        var role = value.Trim().ToUpperInvariant() switch
        {
            "USER" => User,
            "TEAM_MEMBER" => TeamMember,
            "MANAGER" => Manager,
            "DEVELOPER" => Developer,
            "TESTER" => Tester,
            _ => null
        };

        return role is null
            ? Errors.Invalid()
            : role;
    }

    public override string ToString() => Value;

    public static class Errors
    {
        public static Error Required() =>
            CommonErrors.Validation(
                "user.role.required",
                "Роль пользователя обязательна",
                "role");

        public static Error Invalid() =>
            CommonErrors.Validation(
                "user.role.invalid",
                "Недопустимая роль пользователя",
                "role");
    }
}