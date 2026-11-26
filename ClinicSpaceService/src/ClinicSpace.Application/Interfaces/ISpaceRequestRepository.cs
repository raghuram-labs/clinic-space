using ClinicSpace.Application.DTO;
using ClinicSpace.Domain.Entities;

namespace ClinicSpace.Application.Interfaces;

public interface ISpaceRequestRepository
{
    Task<ClinicalSpaceRequest> AddAsync(
        ClinicalSpaceRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SpaceRequestListResponse>> GetByRequesterAsync(
        string requesterId,
        CancellationToken cancellationToken);
}
