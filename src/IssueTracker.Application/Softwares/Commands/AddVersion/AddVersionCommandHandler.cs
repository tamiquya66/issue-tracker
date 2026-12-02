using IssueTracker.Application.Repositories;
using IssueTracker.Application.Softwares.Commands.AddVersion;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.AddVersion;

public class AddVersionCommandHandler : IRequestHandler<AddVersionCommand, Guid>
{
    private readonly ISoftwareRepository _softwareRepository;

    public AddVersionCommandHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task<Guid> Handle(AddVersionCommand request, CancellationToken cancellationToken)
    {
        var software = await _softwareRepository.GetByIdAsync(request.SoftwareId, cancellationToken)
                       ?? throw new KeyNotFoundException("ПО не найдено.");

        // Проверка прав менеджера (M)

        var version = software.AddVersion(request.VersionNumber, request.PlannedReleaseDate);
        await _softwareRepository.AddVersionAsync(version, cancellationToken);

        return version.Id;
    }
}