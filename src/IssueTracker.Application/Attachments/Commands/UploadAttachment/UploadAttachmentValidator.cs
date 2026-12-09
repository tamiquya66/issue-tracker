using FluentValidation;
using IssueTracker.Application.Collaboration;

namespace IssueTracker.Application.Attachments.Commands.UploadAttachment;

public sealed class UploadAttachmentValidator
    : AbstractValidator<UploadAttachmentCommand>
{
    public UploadAttachmentValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage("Имя файла обязательно")
            .MaximumLength(CollaborationLimits.MaxFileNameLength)
            .WithMessage(
                $"Имя файла не длиннее {CollaborationLimits.MaxFileNameLength} символов")
            .Must(name => CollaborationLimits.TryGetMediaType(name, out _))
            .WithMessage(
                $"Недопустимый тип файла. Разрешены: {CollaborationLimits.AllowedExtensions}");

        RuleFor(x => x.SizeBytes)
            .GreaterThan(0)
            .WithMessage("Файл пустой")
            .LessThanOrEqualTo(CollaborationLimits.MaxFileSizeBytes)
            .WithMessage("Размер файла не должен превышать 10 МБ");
    }
}