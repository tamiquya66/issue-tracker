using FluentValidation;

namespace IssueTracker.Application.Bugs.Commands.UpdateBug;

public sealed class UpdateBugValidator : BugReportCommandValidator<UpdateBugCommand>
{
    public UpdateBugValidator()
    {
        RuleFor(command => command.BugId).NotEmpty().WithMessage("Укажите баг");
    }
}
