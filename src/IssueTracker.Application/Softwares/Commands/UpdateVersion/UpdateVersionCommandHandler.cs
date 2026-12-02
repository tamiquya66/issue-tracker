using IssueTracker.Application.Repositories;
using IssueTracker.Application.Softwares.Commands.UpdateVersion;
using MediatR;

namespace IssueTracker.Application.Software.Commands.UpdateVersion;

public class UpdateVersionCommandHandler : IRequestHandler<UpdateVersionCommand>
{
    private readonly ISoftwareRepository _softwareRepository;

    public UpdateVersionCommandHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task Handle(UpdateVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await _softwareRepository.GetVersionByIdAsync(request.VersionId, cancellationToken)
                      ?? throw new KeyNotFoundException("Версия не найдена.");

        // Проверка прав менеджера (M)

        version.Update(request.VersionNumber, request.PlannedReleaseDate);
        _softwareRepository.UpdateVersion(version);
    }
}