using IssueTracker.Contracts.Bugs;
using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Commands.TransitionBug;

public sealed record StartReviewBugCommand(UserId ActorId, Guid BugId) : ICommand;

public sealed record PlanBugCommand(UserId ActorId, Guid BugId, PlanBugRequest Request) : ICommand;

public sealed record RejectBugCommand(UserId ActorId, Guid BugId, RejectBugRequest Request) : ICommand;

public sealed record RequestClarificationBugCommand(UserId ActorId, Guid BugId, RequestClarificationRequest Request) : ICommand;

public sealed record AnswerClarificationBugCommand(UserId ActorId, Guid BugId, AnswerClarificationRequest Request) : ICommand;

public sealed record TakeBugCommand(UserId ActorId, Guid BugId) : ICommand;

public sealed record MarkBugFixedCommand(UserId ActorId, Guid BugId, MarkBugFixedRequest Request) : ICommand;

public sealed record CloseBugCommand(UserId ActorId, Guid BugId) : ICommand;

public sealed record ReturnBugForReworkCommand(UserId ActorId, Guid BugId, ReturnBugForReworkRequest Request) : ICommand;