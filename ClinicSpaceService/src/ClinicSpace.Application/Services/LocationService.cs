using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;

namespace ClinicSpace.Application.Services;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepository;

    public LocationService(
        ILocationRepository locationRepository)
    {
        _locationRepository = locationRepository;
    }

    public async Task<RegionResponse> CreateRegionAsync(RegionRequest request, CancellationToken cancellationToken)
    {
        var regionResponse = await _locationRepository.AddAsync(request, cancellationToken);
        return regionResponse;
    }

    public async Task<SiteResponse> CreateSiteAsync(SiteRequest request, CancellationToken cancellationToken)
    {
        var siteResponse = await _locationRepository.AddAsync(request, cancellationToken);
        return siteResponse;
    }

    public async Task<BuildingResponse> CreateBuildingAsync(BuildingRequest request, CancellationToken cancellationToken)
    {
        var buildingResponse = await _locationRepository.AddAsync(request, cancellationToken);
        // return new BuildingResponse { Id = building.Id, Name = building.Name, SiteId = building.SiteId };
        return buildingResponse;
    }

    public Task<RegionResponse> GetRegionByIdAsync(int regionId, CancellationToken cancellationToken)
    {
        var regionResponse = _locationRepository.GetRegionByIdAsync(regionId, cancellationToken);
        return regionResponse;
    }

    public Task<List<RegionListResponse>> GetRegionsAsync(CancellationToken cancellationToken)
    {
        return _locationRepository.GetRegionsAsync(cancellationToken);
    }

    public Task<SiteResponse> GetSiteByIdAsync(int siteId, CancellationToken cancellationToken)
    {
        var siteResponse = _locationRepository.GetSiteByIdAsync(siteId, cancellationToken);
        return siteResponse;
    }

    public Task<BuildingResponse> GetBuildingByIdAsync(int buildingId, CancellationToken cancellationToken)
    {
        var buildingResponse = _locationRepository.GetBuildingByIdAsync(buildingId, cancellationToken);
        return buildingResponse;
    }

    public Task<LocationResponse> GetLocationByBuildingIdAsync(int buildingId, CancellationToken cancellationToken)
    {
        var locationResponse = _locationRepository.GetLocationByBuildingIdAsync(buildingId, cancellationToken);
        return locationResponse;
    }
}