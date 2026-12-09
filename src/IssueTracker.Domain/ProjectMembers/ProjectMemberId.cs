using CSharpFunctionalExtensions;
using IssueTracker.Shared;

namespace IssueTracker.Domain.ProjectMembers;

public readonly record struct ProjectMemberId
{
    public Guid Value { get; }

    private ProjectMemberId(Guid value)
    {
        Value = value;
    }

    public static ProjectMemberId New()
    {
        return new ProjectMemberId(Guid.NewGuid());
    }

    public static Result<ProjectMemberId, Error> Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            return Errors.Empty();
        }

        return new ProjectMemberId(value);
    }

    public override string ToString() => Value.ToString();

    public static class Errors
    {
        public static Error Empty() =>
            CommonErrors.Validation(
                "project_member.id.empty",
                "Идентификатор пользователя не может быть пустым",
                "id");
    }
}