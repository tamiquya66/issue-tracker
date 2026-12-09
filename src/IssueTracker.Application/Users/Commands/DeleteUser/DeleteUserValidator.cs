using FluentValidation;
using IssueTracker.Domain.Users;
using IssueTracker.Shared.Extensions;

namespace IssueTracker.Application.Users.Commands.DeleteUser;

public sealed class DeleteUserValidator
    : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserValidator()
    {
        RuleFor(x => x.Id)
            .MustBeValueObject(UserId.Create);

        RuleFor(x => x.RequesterId)
            .MustBeValueObject(UserId.Create);
    }
}