using FluentValidation;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared.Extensions;

namespace IssueTracker.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserValidator
    : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Id)
            .MustBeValueObject(UserId.Create);

        RuleFor(x => x.RequesterId)
            .MustBeValueObject(UserId.Create);

        RuleFor(x => x.Email)
            .MustBeValueObject(Email.Create);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Имя пользователя обязательно");
    }
}