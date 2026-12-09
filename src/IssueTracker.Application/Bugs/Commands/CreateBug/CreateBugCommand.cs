using IssueTracker.Contracts.Bugs;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Bugs.Commands.CreateBug;

public sealed record CreateBugCommand(UserId UserId, Guid ProjectId, BugReportRequest Report) : IBugReportCommand;
