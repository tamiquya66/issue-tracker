using FluentValidation;

namespace IssueTracker.Application.Bugs.Commands.CreateBug;

public sealed class CreateBugValidator : BugReportCommandValidator<CreateBugCommand>
{
    public CreateBugValidator()
    {
        RuleFor(command => command.ProjectId).NotEmpty().WithMessage("Укажите проект");
    }
}
