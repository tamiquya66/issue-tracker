using IssueTracker.Shared;

namespace IssueTracker.Application.Errors;

internal static class CollaborationErrors
{
    public static Error CommentNotFound() =>
        CommonErrors.NotFound("comment.not.found", "Комментарий не найден");

    public static Error AttachmentNotFound() =>
        CommonErrors.NotFound("attachment.not.found", "Вложение не найдено");

    public static Error CommentAuthorRequired() =>
        new(
            "comment.author.required",
            "Прикреплять файлы к комментарию может только его автор",
            ErrorType.FORBIDDEN);
}