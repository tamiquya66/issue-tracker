using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

internal static class BugErrors
{
    public static Error NotFound() => CommonErrors.NotFound("bug.not.found", "Баг не найден");

    public static Error TesterRequired() =>
        new("bug.tester.required", "Действие доступно тестировщику проекта", ErrorType.FORBIDDEN);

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
    
    public static Error ActionUnavailable(string action) =>
        CommonErrors.Conflict("bug.action.unavailable", $"Действие '{action}' недоступно для текущего статуса или вашей роли");

    public static Error ManagerRequired() =>
        new("bug.manager.required", "Действие доступно только менеджеру проекта", ErrorType.FORBIDDEN);

    public static Error DeveloperRequired() =>
        new("bug.developer.required", "Действие доступно только разработчику проекта", ErrorType.FORBIDDEN);

    public static Error InvalidTransition(string message) =>
        CommonErrors.Validation("bug.transition.invalid", message);

}
