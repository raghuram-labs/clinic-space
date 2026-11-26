using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.Domain.Entities;

namespace ClinicSpace.Application.Services;

public sealed class SpaceRequestService(ISpaceRequestRepository repository) : ISpaceRequestService
{
    public async Task<SpaceRequestCreatedResponse> CreateRequestAsync(
        CreateSpaceRequestRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.RequestedBy) ||
            request.BudgetId == Guid.Empty ||
            request.BuildingId <= 0 ||
            request.StartDate == default ||
            request.EndDate <= request.StartDate)
        {
            throw new ArgumentException("The space request contains invalid values.", nameof(request));
        }

        var now = DateTime.UtcNow;
        var entity = new ClinicalSpaceRequest
        {
            Id = Guid.NewGuid(),
            RequestedBy = request.RequestedBy,
            BuildingId = request.BuildingId,
            RequestedStartDate = request.StartDate.UtcDateTime,
            RequestedEndDate = request.EndDate.UtcDateTime,
            BudgetId = request.BudgetId,
            IsSinkRequired = request.IsSinkRequired,
            IsClinicalCouchRequired = request.IsClinicalCouchRequired,
            AdditionalInformation = request.AdditionalInfo,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var created = await repository.AddAsync(entity, cancellationToken);
        return new SpaceRequestCreatedResponse
        {
            RequestId = created.Id,
            CreatedAt = new DateTimeOffset(DateTime.SpecifyKind(created.CreatedAt, DateTimeKind.Utc))
        };
    }

    public Task<List<SpaceRequestListResponse>> GetAllRequestsAsync(CancellationToken cancellationToken)
    {
        return repository.GetAllRequestsAsync(cancellationToken);
    }

    public Task<IReadOnlyList<SpaceRequestListResponse>> GetRequestsByUserAsync(
        SpaceRequestListRequest queryParameters,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(queryParameters);

        if (string.IsNullOrWhiteSpace(queryParameters.UserId))
        {
            throw new ArgumentException("A non-empty user ID is required.", nameof(queryParameters));
        }

        return repository.GetByRequesterAsync(queryParameters.UserId, cancellationToken);
    }

    public Task<SpaceRequestActionResponse> UpdateRequestStatusAsync(SpaceRequestActionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.RequestId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.ActionTakenBy))
        {
            throw new ArgumentException("The space request action contains invalid values.", nameof(request));
        }

        return repository.UpdateStatusAsync(request, cancellationToken);
    }
}
