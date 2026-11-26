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
    
    Task<List<SpaceRequestListResponse>> GetAllRequestsAsync(
        CancellationToken cancellationToken);

    Task<SpaceRequestActionResponse> UpdateRequestStatusAsync(
        SpaceRequestActionRequest request,
        CancellationToken cancellationToken);
}
