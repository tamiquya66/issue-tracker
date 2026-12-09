using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Commands.TransitionBug;

internal sealed class BugTransitionService(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
{
    public async Task<Result<BugResponse, Error>> ExecuteAsync(
        UserId actorId,
        Guid bugId,
        string actionName,
        Func<BugContext, CancellationToken, Task<Result<BugData, Error>>> applyTransition,
        CancellationToken cancellationToken)
    {
        var loaded = await BugAccess.LoadAsync(bugs, projects, bugId, actorId, cancellationToken);
        if (loaded.IsFailure)
        {
            return loaded.Error;
        }

        var context = loaded.Value;
        var availableActions = BugAccessPolicy.AvailableActions(context.Bug, context.Membership, actorId);

        if (!availableActions.Contains(actionName, StringComparer.OrdinalIgnoreCase))
        {
            return BugErrors.ActionUnavailable(actionName);
        }

        var transitionResult = await applyTransition(context, cancellationToken);
        if (transitionResult.IsFailure)
        {
            return transitionResult.Error;
        }

        var updatedBug = transitionResult.Value;
        var saved = await bugs.TryUpdateAsync(updatedBug, context.Bug.Revision, cancellationToken);
        if (!saved)
        {
            return BugErrors.ConcurrentUpdate();
        }

        var nextActions = BugAccessPolicy.AvailableActions(updatedBug, context.Membership, actorId);
        return updatedBug.ToResponse(nextActions);
    }

    public BugData ApplyStatusChange(
        BugData bug,
        UserId actorId,
        string action,
        BugStatus nextStatus,
        IEnumerable<BugFieldChange>? extraChanges = null)
    {
        var now = clock.UtcNow;
        var changes = new List<BugFieldChange>
        {
            new("status", BugStatusNames.Format(bug.Status), BugStatusNames.Format(nextStatus))
        };

        if (extraChanges is not null)
        {
            changes.AddRange(extraChanges);
        }

        var entry = new BugHistoryEntry(action, actorId, now, changes.AsReadOnly());

        return bug with
        {
            Status = nextStatus,
            UpdatedAt = now,
            History = [.. bug.History, entry],
            Revision = bug.Revision + 1
        };
    }
}

public sealed class StartReviewBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, StartReviewBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(StartReviewBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "start_review", (ctx, _) =>
        {
            var updated = _service.ApplyStatusChange(ctx.Bug, command.ActorId, "start_review", BugStatus.UnderReview);
            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}

public sealed class PlanBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, PlanBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(PlanBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "plan", async (ctx, ct) =>
        {
            var req = command.Request;
            if (string.IsNullOrWhiteSpace(req.Priority))
            {
                return BugErrors.InvalidTransition("Приоритет обязателен при планировании.");
            }

            if (req.PlannedStart.HasValue && req.Deadline.HasValue && req.Deadline < req.PlannedStart)
            {
                return BugErrors.InvalidTransition("Дедлайн не может быть раньше даты начала.");
            }

            if (req.TargetVersionId.HasValue &&
                !await projects.ContainsVersionAsync(ctx.Bug.Report.SoftwareId, req.TargetVersionId.Value, ct))
            {
                return BugErrors.InvalidTransition("Целевая версия не принадлежит ПО этого бага.");
            }

            var plan = new BugPlanData(
                req.Priority.Trim(),
                req.PlannedStart,
                req.Deadline,
                req.TargetVersionId,
                string.IsNullOrWhiteSpace(req.Reason) ? null : req.Reason.Trim());

            var extraChanges = new List<BugFieldChange>
            {
                new("priority", ctx.Bug.Plan?.Priority, plan.Priority)
            };

            if (plan.TargetVersionId != ctx.Bug.Plan?.TargetVersionId)
            {
                extraChanges.Add(new("target_version_id", ctx.Bug.Plan?.TargetVersionId, plan.TargetVersionId));
            }

            var updated = _service.ApplyStatusChange(ctx.Bug, command.ActorId, "plan", BugStatus.Planned, extraChanges) with
            {
                Plan = plan
            };

            return updated;
        }, cancellationToken);
}

public sealed class RejectBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, RejectBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(RejectBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "reject", (ctx, _) =>
        {
            if (string.IsNullOrWhiteSpace(command.Request.Reason))
            {
                return Task.FromResult(Result.Failure<BugData, Error>(
                    BugErrors.InvalidTransition("Причина отклонения обязательна.")));
            }

            var reason = command.Request.Reason.Trim();
            var updated = _service.ApplyStatusChange(
                ctx.Bug,
                command.ActorId,
                "reject",
                BugStatus.Rejected,
                [new("reason", null, reason)]);

            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}

public sealed class RequestClarificationBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, RequestClarificationBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(RequestClarificationBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "request_clarification", (ctx, _) =>
        {
            if (string.IsNullOrWhiteSpace(command.Request.Question))
            {
                return Task.FromResult(Result.Failure<BugData, Error>(
                    BugErrors.InvalidTransition("Текст вопроса для уточнения обязателен.")));
            }

            var question = command.Request.Question.Trim();
            var updated = _service.ApplyStatusChange(
                ctx.Bug,
                command.ActorId,
                "request_clarification",
                BugStatus.NeedsInfo,
                [new("clarification_question", null, question)]);

            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}

public sealed class AnswerClarificationBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, AnswerClarificationBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(AnswerClarificationBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "answer_clarification", (ctx, _) =>
        {
            if (string.IsNullOrWhiteSpace(command.Request.Answer))
            {
                return Task.FromResult(Result.Failure<BugData, Error>(
                    BugErrors.InvalidTransition("Ответ на уточнение обязателен.")));
            }

            var answer = command.Request.Answer.Trim();
            var updated = _service.ApplyStatusChange(
                ctx.Bug,
                command.ActorId,
                "answer_clarification",
                BugStatus.UnderReview,
                [new("clarification_answer", null, answer)]);

            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}

public sealed class TakeBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, TakeBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(TakeBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "take", (ctx, _) =>
        {
            var updated = _service.ApplyStatusChange(
                ctx.Bug,
                command.ActorId,
                "take",
                BugStatus.InProgress,
                [new("assignee_id", ctx.Bug.AssigneeId?.Value, command.ActorId.Value)]) with
            {
                AssigneeId = command.ActorId
            };

            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}
public sealed class MarkBugFixedHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, MarkBugFixedCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(MarkBugFixedCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "mark_fixed", async (ctx, ct) =>
        {
            var req = command.Request;
            if (string.IsNullOrWhiteSpace(req.Description))
            {
                return BugErrors.InvalidTransition("Описание исправления обязательно.");
            }

            if (!await projects.ContainsVersionAsync(ctx.Bug.Report.SoftwareId, req.VersionId, ct))
            {
                return BugErrors.InvalidTransition("Указанная версия исправления не принадлежит ПО этого бага.");
            }

            var links = (req.Links ?? Array.Empty<string>())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            var fixAttempt = new BugFixAttemptData(
                Guid.NewGuid(),
                command.ActorId,
                req.VersionId,
                req.Description.Trim(),
                links,
                clock.UtcNow);

            var updated = _service.ApplyStatusChange(
                ctx.Bug,
                command.ActorId,
                "mark_fixed",
                BugStatus.Fixed,
                [
                    new("fix_version_id", ctx.Bug.CurrentFixAttempt?.VersionId, fixAttempt.VersionId),
                    new("fix_links", ctx.Bug.CurrentFixAttempt?.Links, fixAttempt.Links)
                ]) with
            {
                CurrentFixAttempt = fixAttempt
            };

            return updated;
        }, cancellationToken);
}

public sealed class CloseBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, CloseBugCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(CloseBugCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "close", (ctx, _) =>
        {
            var updated = _service.ApplyStatusChange(ctx.Bug, command.ActorId, "close", BugStatus.Closed);
            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}

public sealed class ReturnBugForReworkHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock)
    : ICommandHandler<BugResponse, ReturnBugForReworkCommand>
{
    private readonly BugTransitionService _service = new(bugs, projects, clock);

    public Task<Result<BugResponse, Error>> Handle(ReturnBugForReworkCommand command, CancellationToken cancellationToken) =>
        _service.ExecuteAsync(command.ActorId, command.BugId, "return_for_rework", (ctx, _) =>
        {
            if (string.IsNullOrWhiteSpace(command.Request.Reason))
            {
                return Task.FromResult(Result.Failure<BugData, Error>(
                    BugErrors.InvalidTransition("Причина возврата на доработку обязательна.")));
            }

            var reason = command.Request.Reason.Trim();
            var updated = _service.ApplyStatusChange(
                ctx.Bug,
                command.ActorId,
                "return_for_rework",
                BugStatus.InProgress,
                [new("rework_reason", null, reason)]);

            return Task.FromResult(Result.Success<BugData, Error>(updated));
        }, cancellationToken);
}
