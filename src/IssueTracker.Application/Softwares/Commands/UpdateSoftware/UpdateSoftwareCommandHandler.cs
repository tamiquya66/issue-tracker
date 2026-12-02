using IssueTracker.Application.Repositories;
using IssueTracker.Application.Softwares.Commands.UpdateSoftware;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateSoftware;

public class UpdateSoftwareCommandHandler : IRequestHandler<UpdateSoftwareCommand>
{
    private readonly ISoftwareRepository _softwareRepository;

    public UpdateSoftwareCommandHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task Handle(UpdateSoftwareCommand request, CancellationToken cancellationToken)
    {
        var software = await _softwareRepository.GetByIdAsync(request.SoftwareId, cancellationToken)
                       ?? throw new KeyNotFoundException("ПО не найдено.");

        // проверка прав менеджера (M) ч/з ProjectId

        software.Update(
            request.Name,
            request.Description,
            request.RepositoryUrl,
            request.Environment);

        _softwareRepository.Update(software);
    }
}