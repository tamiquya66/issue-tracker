using FluentValidation;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Commands;

public interface IBugReportCommand : ICommandValidation
{
    BugReportRequest Report { get; }
}

public abstract class BugReportCommandValidator<T> : AbstractValidator<T> where T : IBugReportCommand
{
    protected BugReportCommandValidator()
    {
        RuleFor(command => command.Report.Title).NotEmpty()
            .WithMessage("Укажите заголовок бага").OverridePropertyName(nameof(BugReportRequest.Title));
        RuleFor(command => command.Report.Description).NotEmpty()
            .WithMessage("Укажите описание бага").OverridePropertyName(nameof(BugReportRequest.Description));
        RuleFor(command => command.Report.SoftwareId).NotEmpty()
            .WithMessage("Укажите ПО").OverridePropertyName(nameof(BugReportRequest.SoftwareId));
        RuleFor(command => command.Report.VersionId).NotEmpty()
            .WithMessage("Укажите версию ПО").OverridePropertyName(nameof(BugReportRequest.VersionId));
        RuleFor(command => command.Report.ReproductionSteps).NotEmpty()
            .WithMessage("Укажите шаги воспроизведения").OverridePropertyName(nameof(BugReportRequest.ReproductionSteps));
        RuleForEach(command => command.Report.ReproductionSteps).NotEmpty()
            .WithMessage("Шаг воспроизведения не может быть пустым").OverridePropertyName(nameof(BugReportRequest.ReproductionSteps));
        RuleFor(command => command.Report.ExpectedResult).NotEmpty()
            .WithMessage("Укажите ожидаемый результат").OverridePropertyName(nameof(BugReportRequest.ExpectedResult));
        RuleFor(command => command.Report.ActualResult).NotEmpty()
            .WithMessage("Укажите фактический результат").OverridePropertyName(nameof(BugReportRequest.ActualResult));
        RuleFor(command => command.Report.Severity).NotEmpty()
            .WithMessage("Укажите серьёзность бага").OverridePropertyName(nameof(BugReportRequest.Severity));
    }
}
