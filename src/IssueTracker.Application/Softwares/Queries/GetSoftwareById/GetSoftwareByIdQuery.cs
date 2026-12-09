using IssueTracker.Contracts.Softwares;
using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareById;

public record GetSoftwareByIdQuery(Guid SoftwareId, UserId UserId) : IRequest<Result<SoftwareDetailsResponse, Error>>;