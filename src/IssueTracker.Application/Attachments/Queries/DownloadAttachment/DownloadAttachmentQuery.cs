using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Attachments.Queries.DownloadAttachment;

public sealed record DownloadAttachmentQuery(
    UserId UserId,
    Guid AttachmentId) : IQuery;