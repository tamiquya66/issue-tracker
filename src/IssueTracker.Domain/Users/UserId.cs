using IssueTracker.Shared;
using CSharpFunctionalExtensions;

namespace IssueTracker.Domain.Users;

/// <summary>
/// Идентификатор пользователя.
/// </summary>
public readonly record struct UserId
{
    public Guid Value { get; }

    private UserId(Guid value)
    {
        Value = value;
    }

    /// <summary>
    /// Создание нового идентификатора.
    /// </summary>
    public static UserId New()
    {
        return new UserId(Guid.NewGuid());
    }

    /// <summary>
    /// Создание идентификатора из существующего Guid.
    /// </summary>
    public static Result<UserId, Error> Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            return Errors.Empty();
        }

        return new UserId(value);
    }

    public override string ToString() => Value.ToString();

    public static class Errors
    {
        public static Error Empty() =>
            CommonErrors.Validation(
                "user.id.empty",
                "Идентификатор пользователя не может быть пустым",
                "id");
    }
}