using IssueTracker.Contracts.Softwares;
using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Software.Queries.GetProjectSoftware;

public record GetProjectSoftwareQuery(Guid ProjectId, UserId UserId) : IRequest<Result<List<SoftwareListItemResponse>, Error>>;