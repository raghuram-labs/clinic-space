using ClinicSpace.Application.DTO;

namespace ClinicSpace.Application.Interfaces;

public interface ISpaceRequestService
{
    Task<SpaceRequestCreatedResponse> CreateRequestAsync(
        CreateSpaceRequestRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SpaceRequestListResponse>> GetRequestsByUserAsync(
        SpaceRequestListRequest queryParameters,
        CancellationToken cancellationToken);
}
