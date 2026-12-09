using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

public static class UserErrors
{
    public static Error NotFound() =>
        CommonErrors.NotFound(
            "user.not_found",
            "Пользователь не найден");

    public static Error Forbidden() =>
        new(
            "user.forbidden",
            "Недостаточно прав для этого действия",
            ErrorType.FORBIDDEN);
}