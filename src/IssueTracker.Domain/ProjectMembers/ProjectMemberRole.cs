/*
using CSharpFunctionalExtensions;

using IssueTracker.Shared;

namespace IssueTracker.Domain.ProjectMembers;

public sealed record ProjectMemberRole
{
    public static ProjectMemberRole SoftwareTester { get; } = new("SOFTWARE_TESTER");
    public static ProjectMemberRole SoftwareDeveloper { get; } = new("SOFTWARE_DEVELOPER");
    public static ProjectMemberRole ProjectOwner { get; } = new("PROJECT_OWNER");

    public string Value { get; }

    private ProjectMemberRole(string value)
    {
        Value = value;
    }

    public static Result<ProjectMemberRole, Error> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Required();
        }

        var role = value.Trim().ToUpperInvariant() switch
        {
            "READER" => Reader,
            "LIBRARIAN" => Librarian,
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
*/