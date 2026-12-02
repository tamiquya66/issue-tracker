using FluentValidation;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared.Extensions;

namespace IssueTracker.Application.Auth.Commands.Register;

public sealed class RegisterValidator
    : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email)
            .MustBeValueObject(Email.Create);

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Пароль обязателен")
            .MinimumLength(8)
            .WithMessage("Минимальная длина пароля — 8 символов")
            .Must(password =>
                password is not null &&
                password.Any(char.IsLetter) &&
                password.Any(char.IsDigit))
            .WithMessage("Пароль должен содержать буквы и цифры");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Имя пользователя обязательно");
    }
}