using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateSoftware;

public class UpdateSoftwareCommandHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<UpdateSoftwareCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(UpdateSoftwareCommand request, CancellationToken cancellationToken)
    {
        var software = await softwareRepository.GetByIdAsync(request.SoftwareId, cancellationToken);
        if (software is null)
        {
            return SoftwareErrors.NotFound();
        }

        var accessError = await SoftwareAccess.CheckAsync(projects, software.ProjectId, request.UserId, true, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        software.Update(request.Name, request.Description, request.RepositoryUrl, request.Environment);
        softwareRepository.Update(software);
        return UnitResult.Success<Error>();
    }
}
