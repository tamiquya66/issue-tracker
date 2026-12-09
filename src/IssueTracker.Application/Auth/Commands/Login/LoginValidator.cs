using FluentValidation;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared.Extensions;

namespace IssueTracker.Application.Auth.Commands.Login;

public sealed class LoginValidator
    : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .MustBeValueObject(Email.Create);

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Пароль обязателен");
    }
}