using FluentValidation;

namespace IssueTracker.Application.Projects.Commands.CreateProject;

public sealed class CreateProjectValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название проекта обязательно");

        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage("Ключ проекта обязателен");
    }
}
