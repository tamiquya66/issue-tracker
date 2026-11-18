using System.Net.Mail;
using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;
using IssueTracker.Shared;

namespace IssueTracker.Domain.Users;

/// <summary>
/// Адрес электронной почты пользователя.
/// </summary>
public sealed record Email
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Создание адреса электронной почты.
    /// </summary>
    public static Result<Email, Error> Create(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Errors.Required();
        }

        var normalized = email.Trim().ToLowerInvariant();

        if (normalized.Length > 254 ||
            !EmailRegex.IsMatch(normalized) ||
            !MailAddress.TryCreate(normalized, out var address) ||
            !string.Equals(
                address.Address,
                normalized,
                StringComparison.OrdinalIgnoreCase))
        {
            return Errors.InvalidFormat();
        }

        return new Email(normalized);
    }

    public override string ToString() => Value;

    private static readonly Regex EmailRegex = new(
        @"\A[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@[a-z0-9](?:[a-z0-9-]*[a-z0-9])?(?:\.[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)+\z",
        RegexOptions.Compiled | RegexOptions.CultureInvariant,
        TimeSpan.FromMilliseconds(100));

    public static class Errors
    {
        public static Error Required() =>
            CommonErrors.Validation(
                "user.email.required",
                "Email обязателен для заполнения",
                "email");

        public static Error InvalidFormat() =>
            CommonErrors.Validation(
                "user.email.invalid",
                "Некорректный формат email",
                "email");
    }
}