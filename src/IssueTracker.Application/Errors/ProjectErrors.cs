using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

internal static class ProjectErrors
{
    public static Error NotFound() =>
        CommonErrors.NotFound("project.not.found", "Проект не найден");

    public static Error ManagerRequired() =>
        new("project.manager.required", "Действие доступно руководителю проекта", ErrorType.FORBIDDEN);
}
