using FluentValidation;

namespace IssueTracker.Application.Projects.Commands.UpdateProject;

public sealed class UpdateProjectValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("Идентификатор проекта обязателен");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название проекта обязательно");

        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage("Ключ проекта обязателен");
    }
}
