using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Exceptions;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.Domain.Entities;
using ClinicSpace.Domain.Enums;
using ClinicSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Repositories;

public sealed class SpaceRequestRepository(ClinicSpaceDbContext dbContext) : ISpaceRequestRepository
{
    public async Task<ClinicalSpaceRequest> AddAsync(
        ClinicalSpaceRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await dbContext.ClinicalSpaceRequests.AddAsync(request, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return request;
    }

    public async Task<IReadOnlyList<SpaceRequestListResponse>> GetByRequesterAsync(
        string requesterId,
        CancellationToken cancellationToken)
    {
        var requests = await dbContext.ClinicalSpaceRequests
            .AsNoTracking()
            .Where(request => request.RequestedBy == requesterId)
            .Select(request => new
            {
                request.Id,
                RequesterFirstName = request.RequestedByUser.FirstName,
                RequesterLastName = request.RequestedByUser.LastName,
                RequesterEmail = request.RequestedByUser.EmailId,
                Region = request.Building.Site.Region.Name,
                Site = request.Building.Site.Name,
                Building = request.Building.Name,
                BuildingId = request.Building.Id,
                request.RequestedStartDate,
                request.RequestedEndDate,
                request.BudgetId,
                BudgetFirstName = request.Budget.FirstName,
                BudgetLastName = request.Budget.LastName,
                BudgetEmail = request.Budget.EmailId,
                request.Budget.CostCode,
                request.IsActive,
                request.IsSinkRequired,
                request.IsClinicalCouchRequired,
                AdditionalInfo = request.AdditionalInformation,
                request.CreatedAt,
                request.UpdatedAt,
                LatestStatus = dbContext.ClinicalSpaceStatuses
                    .Where(status => status.ClinicalSpaceRequestId == request.Id)
                    .OrderByDescending(status => status.CreatedAt)
                    .ThenByDescending(status => status.Id)
                    .Select(status => new
                    {
                        status.Status,
                        status.ActionTakenBy,
                        status.StatusNote
                    })
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return requests.Select(request => new SpaceRequestListResponse
        {
            RequestId = request.Id,
            RequesterFirstName = request.RequesterFirstName,
            RequesterLastName = request.RequesterLastName,
            RequesterEmail = request.RequesterEmail,
            Region = request.Region,
            Site = request.Site,
            Building = request.Building,
            BuildingId = request.BuildingId,
            StartDate = AsUtc(request.RequestedStartDate),
            EndDate = AsUtc(request.RequestedEndDate),
            Status = request.LatestStatus?.Status.ToString(),
            // StatusDescription = Enum.GetName(typeof(SpaceStatus), request.LatestStatus?.Status),
            BudgetId = request.BudgetId,
            BudgetFirstName = request.BudgetFirstName,
            BudgetLastName = request.BudgetLastName,
            BudgetEmail = request.BudgetEmail,
            CostCode = request.CostCode,
            IsActive = request.IsActive,
            IsSinkRequired = request.IsSinkRequired,
            IsClinicalCouchRequired = request.IsClinicalCouchRequired,
            AdditionalInfo = request.AdditionalInfo,
            ActionTakenBy = request.LatestStatus?.ActionTakenBy,
            StatusNotes = request.LatestStatus?.StatusNote,
            CreatedAt = AsUtc(request.CreatedAt),
            UpdatedAt = AsUtc(request.UpdatedAt)
        }).ToArray();
    }

    private static DateTimeOffset AsUtc(DateTime value) =>
        new(DateTime.SpecifyKind(value, DateTimeKind.Utc));

    public async Task<List<SpaceRequestListResponse>> GetAllRequestsAsync(CancellationToken cancellationToken)
    {
        var requests = await dbContext.ClinicalSpaceRequests
            .AsNoTracking()
            .Select(request => new
            {
                request.Id,
                RequesterFirstName = request.RequestedByUser.FirstName,
                RequesterLastName = request.RequestedByUser.LastName,
                RequesterEmail = request.RequestedByUser.EmailId,
                Region = request.Building.Site.Region.Name,
                Site = request.Building.Site.Name,
                Building = request.Building.Name,
                BuildingId = request.Building.Id,
                request.RequestedStartDate,
                request.RequestedEndDate,
                request.BudgetId,
                BudgetFirstName = request.Budget.FirstName,
                BudgetLastName = request.Budget.LastName,
                BudgetEmail = request.Budget.EmailId,
                request.Budget.CostCode,
                request.IsActive,
                request.IsSinkRequired,
                request.IsClinicalCouchRequired,
                AdditionalInfo = request.AdditionalInformation,
                request.CreatedAt,
                request.UpdatedAt,
                LatestStatus = dbContext.ClinicalSpaceStatuses
                    .Where(status => status.ClinicalSpaceRequestId == request.Id)
                    .OrderByDescending(status => status.CreatedAt)
                    .ThenByDescending(status => status.Id)
                    .Select(status => new
                    {
                        status.Status,
                        status.ActionTakenBy,
                        status.StatusNote
                    })
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return requests.Select(request => new SpaceRequestListResponse
        {
            RequestId = request.Id,
            RequesterFirstName = request.RequesterFirstName,
            RequesterLastName = request.RequesterLastName,
            RequesterEmail = request.RequesterEmail,
            Region = request.Region,
            Site = request.Site,
            Building = request.Building,
            BuildingId = request.BuildingId,
            StartDate = AsUtc(request.RequestedStartDate),
            EndDate = AsUtc(request.RequestedEndDate),
            Status = request.LatestStatus?.Status.ToString(),
            // StatusDescription = Enum.GetName(typeof(SpaceStatus), request.LatestStatus?.Status),
            BudgetId = request.BudgetId,
            BudgetFirstName = request.BudgetFirstName,
            BudgetLastName = request.BudgetLastName,
            BudgetEmail = request.BudgetEmail,
            CostCode = request.CostCode,
            IsActive = request.IsActive,
            IsSinkRequired = request.IsSinkRequired,
            IsClinicalCouchRequired = request.IsClinicalCouchRequired,
            AdditionalInfo = request.AdditionalInfo,
            ActionTakenBy = request.LatestStatus?.ActionTakenBy,
            StatusNotes = request.LatestStatus?.StatusNote,
            CreatedAt = AsUtc(request.CreatedAt),
            UpdatedAt = AsUtc(request.UpdatedAt)
        }).ToList();
    }

    public async Task<SpaceRequestActionResponse> UpdateStatusAsync(SpaceRequestActionRequest request, CancellationToken cancellationToken)
    {
        var spaceRequest = await dbContext.ClinicalSpaceRequests
            .FirstOrDefaultAsync(r => r.Id == request.RequestId, cancellationToken);

        if (spaceRequest == null)
        {
            throw new ResourceNotFoundException($"Space request with ID {request.RequestId} not found.");
        }

        var status = await dbContext.ClinicalSpaceStatuses
            .Where(item => item.ClinicalSpaceRequestId == request.RequestId)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var now = DateTime.UtcNow;
        if (status is null)
        {
            status = new ClinicalSpaceStatus
            {
                ClinicalSpaceRequestId = request.RequestId,
                CreatedAt = now
            };

            await dbContext.ClinicalSpaceStatuses.AddAsync(status, cancellationToken);
        }

        status.Status = request.Status;
        status.ActionTakenBy = request.ActionTakenBy;
        status.StatusNote = request.StatusNotes;
        status.UpdatedAt = now;

        await dbContext.SaveChangesAsync(cancellationToken);

        var updatedStatusResponse = await (
            from css in dbContext.ClinicalSpaceStatuses
            join csr in dbContext.ClinicalSpaceRequests
                on css.ClinicalSpaceRequestId equals csr.Id
            join actionTakenByUser in dbContext.Users
                on css.ActionTakenBy equals actionTakenByUser.Id
            join requestedByUser in dbContext.Users
                on csr.RequestedBy equals requestedByUser.Id
            where css.Id == status.Id
            select new SpaceRequestActionResponse
            {
                RequestId = csr.Id,
                ClinicalSpaceStatusId = css.Id,
                ClinicalSpaceRequestId = csr.Id,
                ActionTakenBy = actionTakenByUser.Id,
                ActionTakenByFirstName = actionTakenByUser.FirstName,
                ActionTakenByLastName = actionTakenByUser.LastName,
                ActionTakenByEmail = actionTakenByUser.EmailId,
                StatusNotes = css.StatusNote,
                Status = css.Status,
                RequestedBy = requestedByUser.Id,
                RequestedByFirstName = requestedByUser.FirstName,
                RequestedByLastName = requestedByUser.LastName,
                RequestedByEmail = requestedByUser.EmailId
            })
            .SingleOrDefaultAsync(cancellationToken);

        return updatedStatusResponse
            ?? throw new InvalidOperationException($"Failed to retrieve the updated status for space request with ID {request.RequestId}.");
    }
}
