using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

public static class AuthErrors
{
    public static Error EmailAlreadyExists() =>
        CommonErrors.Conflict(
            "auth.email.already.exists",
            "Пользователь с таким email уже существует",
            "email");

    public static Error InvalidCredentials() =>
        CommonErrors.Unauthorized(
            "auth.invalid.credentials",
            "Неверный email или пароль");

    public static Error InvalidToken() =>
        CommonErrors.Unauthorized(
            "auth.token.invalid",
            "Токен отсутствует или недействителен");
}