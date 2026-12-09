using CSharpFunctionalExtensions;
using IssueTracker.Domain.ProjectMembers;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared;

namespace IssueTracker.Domain.Users;

public sealed class User
{
    public UserId Id { get; private set; }

    public Email Email { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public UserRole Role { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // EF Core
    private User()
    {
    }

    private User(
        UserId id,
        Email email,
        string passwordHash,
        string name,
        UserRole role,
        DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Name = name;
        Role = role;
        IsActive = true;
        CreatedAt = createdAt;
    }

    public static Result<User, Error> Create(
        Email email,
        string passwordHash,
        string? name,
        UserRole role,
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

        return new User(
            UserId.New(),
            email,
            passwordHash,
            name.Trim(),
            role,
            createdAt);
    }

    public UnitResult<Error> UpdateDetails(
        Email email,
        string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Errors.NameRequired();
        }

        Email = email;
        Name = name.Trim();

        return UnitResult.Success<Error>();
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public static class Errors
    {
        public static Error PasswordHashRequired() =>
            CommonErrors.Validation(
                "user.password_hash.required",
                "Хэш пароля не может быть пустым");

        public static Error NameRequired() =>
            CommonErrors.Validation(
                "user.name.required",
                "Имя пользователя обязательно",
                "name");
    }
}