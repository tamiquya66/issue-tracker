using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Software.Queries.GetSoftwareById;

public record GetSoftwareByIdQuery(Guid SoftwareId) : IRequest<SoftwareDetailsResponse>;