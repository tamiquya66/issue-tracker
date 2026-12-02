using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Software.Queries.GetProjectSoftware;

public record GetProjectSoftwareQuery(Guid ProjectId) : IRequest<List<SoftwareListItemResponse>>;