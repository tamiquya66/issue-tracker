using IssueTracker.Contracts.Bugs;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Bugs.Commands.UpdateBug;

public sealed record UpdateBugCommand(UserId UserId, Guid BugId, BugReportRequest Report) : IBugReportCommand;
