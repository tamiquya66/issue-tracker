using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Software.Queries.GetSoftwareVersions;

public record GetSoftwareVersionsQuery(Guid SoftwareId) : IRequest<List<VersionResponse>>;