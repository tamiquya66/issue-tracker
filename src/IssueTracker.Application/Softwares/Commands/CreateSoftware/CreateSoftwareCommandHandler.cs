using IssueTracker.Application.Repositories;
using IssueTracker.Application.Softwares.Commands.CreateSoftware;
using IssueTracker.Domain.Softwares;
using MediatR;


namespace IssueTracker.Application.Softwares.Commands.CreateSoftware;

public class CreateSoftwareCommandHandler : IRequestHandler<CreateSoftwareCommand, Guid>
{
    private readonly ISoftwareRepository _softwareRepository;
    private readonly IProjectRepository _projectRepository; // Используем существующий репозиторий проектов

    public CreateSoftwareCommandHandler(
        ISoftwareRepository softwareRepository,
        IProjectRepository projectRepository)
    {
        _softwareRepository = softwareRepository;
        _projectRepository = projectRepository;
    }

    public async Task<Guid> Handle(CreateSoftwareCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetForUserAsync(request.ProjectId, request.UserId, cancellationToken)
                      ?? throw new KeyNotFoundException("Проект не найден.");

        // проверка роли Менеджер проекта!!!!!!!!!!!!!
        // if (!project.IsManager(request.CurrentUserId)) throw new UnauthorizedAccessException();

        var software = new Domain.Softwares.Software(
            request.ProjectId,
            request.Name,
            request.Description,
            request.RepositoryUrl,
            request.Environment);

        if (request.Versions is { Count: > 0 })
        {
            foreach (var v in request.Versions)
            {
                software.AddVersion(v.VersionNumber, v.PlannedReleaseDate);
            }
        }

        await _softwareRepository.AddAsync(software, cancellationToken);
        return software.Id;
    }
}