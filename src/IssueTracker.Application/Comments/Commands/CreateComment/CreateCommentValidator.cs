using FluentValidation;
using IssueTracker.Application.Collaboration;

namespace IssueTracker.Application.Comments.Commands.CreateComment;

public sealed class CreateCommentValidator
    : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .WithMessage("Текст комментария обязателен")
            .Must(text => string.IsNullOrWhiteSpace(text) ||
                          text.Trim().Length <= CollaborationLimits.MaxCommentLength)
            .WithMessage(
                $"Комментарий не длиннее {CollaborationLimits.MaxCommentLength} символов");
    }
}