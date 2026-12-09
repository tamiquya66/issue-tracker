using FluentValidation;

namespace IssueTracker.Application.Projects.Commands.DeleteProject;

public sealed class DeleteProjectValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("Идентификатор проекта обязателен");
    }
}
