using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Attachments.Queries.GetBugAttachments;

public sealed record GetBugAttachmentsQuery(UserId UserId, Guid BugId) : IQuery;
