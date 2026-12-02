using IssueTracker.Application.Repositories;
using IssueTracker.Application.Software.Commands.ReleaseVersion;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.ReleaseVersion;

public class ReleaseVersionCommandHandler : IRequestHandler<ReleaseVersionCommand>
{
    private readonly ISoftwareRepository _softwareRepository;

    public ReleaseVersionCommandHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task Handle(ReleaseVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await _softwareRepository.GetVersionByIdAsync(request.VersionId, cancellationToken)
                      ?? throw new KeyNotFoundException("Версия не найдена.");

        if (version.IsReleased)
            throw new InvalidOperationException("Версия уже выпущена.");

        version.Release();
        _softwareRepository.UpdateVersion(version);
    }
}