using ClinicSpace.Application.DTO;
using ClinicSpace.Domain.Entities;

namespace ClinicSpace.Application.Interfaces;
public interface ILocationRepository
{
    Task<RegionResponse> AddAsync(   
        RegionRequest request,
        CancellationToken cancellationToken);
        Task<SiteResponse> AddAsync(
        SiteRequest request,
        CancellationToken cancellationToken);
    Task<BuildingResponse> AddAsync(
        BuildingRequest request,
        CancellationToken cancellationToken);
    Task<RegionResponse> GetRegionByIdAsync(
        int regionId,
        CancellationToken cancellationToken);
    Task<List<RegionListResponse>> GetRegionsAsync(
        CancellationToken cancellationToken);
    Task<SiteResponse> GetSiteByIdAsync(
        int siteId,
        CancellationToken cancellationToken);
    Task<BuildingResponse> GetBuildingByIdAsync(
        int buildingId,
        CancellationToken cancellationToken);
    Task<LocationResponse> GetLocationByBuildingIdAsync(
            int buildingId,
            CancellationToken cancellationToken);
}
