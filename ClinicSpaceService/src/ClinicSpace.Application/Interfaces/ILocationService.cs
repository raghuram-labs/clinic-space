using ClinicSpace.Application.DTO;


namespace ClinicSpace.Application.Interfaces;
public interface ILocationService
{
    Task<RegionResponse> CreateRegionAsync(
        RegionRequest request,
        CancellationToken cancellationToken);
    Task<SiteResponse> CreateSiteAsync(
        SiteRequest request,
        CancellationToken cancellationToken);
    Task<BuildingResponse> CreateBuildingAsync(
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
