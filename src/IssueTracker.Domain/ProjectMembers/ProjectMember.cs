using CSharpFunctionalExtensions;
using IssueTracker.Domain.ProjectMembers;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared;

namespace IssueTracker.Domain.ProjectMembers;

public sealed class ProjectMember
{
    public ProjectMemberId Id { get; private set; }

    public Email Email { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    //public ProjectMemberRole Role { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // EF Core
    private ProjectMember()
    {
    }

    private ProjectMember(
        ProjectMemberId id,
        Email email,
        string passwordHash,
        string name,
       //ProjectMemberRole role,
        DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Name = name;
        //Role = role;
        IsActive = true;
        CreatedAt = createdAt;
    }

    public static Result<ProjectMember, Error> Create(
        Email email,
        string passwordHash,
        string? name,
        //ProjectMemberRole role,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            return Errors.PasswordHashRequired();
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Errors.NameRequired();
        }

        return new ProjectMember(
            ProjectMemberId.New(),
            email,
            passwordHash,
            name.Trim(),
            //role,
            createdAt);
    }

    public static class Errors
    {
        public static Error PasswordHashRequired() =>
            CommonErrors.Validation(
                "project_member.password_hash.required",
                "Хэш пароля не может быть пустым");

        public static Error NameRequired() =>
            CommonErrors.Validation(
                "project_member.name.required",
                "Имя пользователя обязательно",
                "name");
    }
}