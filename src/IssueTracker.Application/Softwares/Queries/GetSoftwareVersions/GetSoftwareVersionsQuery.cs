using IssueTracker.Contracts.Softwares;
using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareVersions;

public record GetSoftwareVersionsQuery(Guid SoftwareId, UserId UserId) : IRequest<Result<List<VersionResponse>, Error>>;