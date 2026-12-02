using FluentValidation;

namespace IssueTracker.Application.Bugs.Queries.GetBugs;

public sealed class GetBugsValidator : AbstractValidator<GetBugsQuery>
{
    public GetBugsValidator()
    {
        RuleFor(query => query.ProjectId).NotEmpty().WithMessage("Укажите проект");
        RuleFor(query => query.Status)
            .Must(status => string.IsNullOrWhiteSpace(status) || BugStatusNames.TryParse(status, out _))
            .WithMessage("Указан неизвестный статус бага");
        RuleFor(query => query.Filter)
            .Must(filter => string.IsNullOrWhiteSpace(filter) ||
                filter.Trim().ToLowerInvariant() is "mine" or "free" or "awaiting_verification")
            .WithMessage("Допустимые выборки: mine, free, awaiting_verification");
        RuleFor(query => query.SoftwareId)
            .Must(softwareId => softwareId != Guid.Empty).WithMessage("Укажите идентификатор ПО");
        RuleFor(query => query.Page).GreaterThan(0).WithMessage("Номер страницы должен быть больше нуля");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100).WithMessage("Размер страницы должен быть от 1 до 100");
    }
}
