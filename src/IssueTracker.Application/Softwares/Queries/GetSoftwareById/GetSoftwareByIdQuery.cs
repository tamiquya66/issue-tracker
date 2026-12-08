using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareById;

public record GetSoftwareByIdQuery(Guid SoftwareId) : IRequest<SoftwareDetailsResponse>;