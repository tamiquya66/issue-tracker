using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

internal static class SoftwareErrors
{
    internal static Error NotFound() => CommonErrors.NotFound("Software.NotFound", "ПО не найдено.");
    internal static Error VersionNotFound() => CommonErrors.NotFound("SoftwareVersion.NotFound", "Версия не найдена.");
    internal static Error AlreadyReleased() => CommonErrors.Conflict("SoftwareVersion.AlreadyReleased", "Версия уже выпущена.");
}
