using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

internal static class BugErrors
{
    public static Error NotFound() => CommonErrors.NotFound("bug.not.found", "Баг не найден");

    public static Error ReporterRequired() =>
        new("bug.reporter.required", "Действие доступно руководителю или тестировщику проекта", ErrorType.FORBIDDEN);

    public static Error AuthorRequired() =>
        new("bug.author.required", "Баг-репорт может редактировать только его автор", ErrorType.FORBIDDEN);

    public static Error NotEditable() =>
        CommonErrors.Conflict("bug.edit.unavailable", "Закрытые и отклонённые баги нельзя редактировать");

    public static Error ConcurrentUpdate() =>
        CommonErrors.Conflict("bug.concurrent.update", "Баг уже изменился. Обновите карточку и повторите запрос");

    public static Error SoftwareOutsideProject() =>
        CommonErrors.Validation("bug.software.invalid", "ПО не найдено в этом проекте", "software_id");

    public static Error VersionOutsideSoftware() =>
        CommonErrors.Validation("bug.version.invalid", "Версия не найдена у выбранного ПО", "version_id");
}
