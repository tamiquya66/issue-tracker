using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareVersions;

public record GetSoftwareVersionByIdQuery(Guid SoftwareId, Guid VersionId) : IRequest<VersionResponse>;