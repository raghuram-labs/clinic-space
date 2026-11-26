using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Exceptions;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.Infrastructure.Persistence;

namespace ClinicSpace.Infrastructure.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly ClinicSpaceDbContext _dbContext;

    public LocationRepository(ClinicSpaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RegionResponse> AddAsync(RegionRequest request, CancellationToken cancellationToken)
    {
        var region = new Domain.Entities.Region
        {
            Name = request.Name
        };
        await _dbContext.Regions.AddAsync(region, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        // await _dbContext.Entry(region).ReloadAsync(cancellationToken);
        var regionResponse = new RegionResponse
        {
            Id = region.Id,
            Name = region.Name
        };
        return regionResponse;
    }

    public async Task<SiteResponse> AddAsync(SiteRequest request, CancellationToken cancellationToken)
    {
        var site = new Domain.Entities.Site
        {
            Name = request.Name,
            RegionId = request.RegionId
        };
        await _dbContext.Sites.AddAsync(site, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        var siteResponse = new SiteResponse
        {
            Id = site.Id,
            Name = site.Name,
            RegionId = site.RegionId
        };
        return siteResponse;
    }

    public async Task<BuildingResponse> AddAsync(BuildingRequest request, CancellationToken cancellationToken)
    {
        var building = new Domain.Entities.Building
        {
            Name = request.Name,
            SiteId = request.SiteId
        };
        await _dbContext.Buildings.AddAsync(building, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        var buildingResponse = new BuildingResponse
        {
            Id = building.Id,
            Name = building.Name,
            SiteId = building.SiteId
        };
        return buildingResponse;
    }

    public async Task<LocationResponse> GetLocationByBuildingIdAsync(int buildingId, CancellationToken cancellationToken)
    {
        var location = _dbContext.Buildings
        .Join(
            _dbContext.Sites,
            building => building.SiteId,
            site => site.Id,
            (building, site) => new { Building = building, Site = site }
        )
        .Join(
            _dbContext.Regions,
            bs => bs.Site.RegionId,
            region => region.Id,
            (bs, region) => new { bs.Building, bs.Site, Region = region }
        )
        .Where(bsr => bsr.Building.Id == buildingId)
        .Select(bsr => new LocationResponse
        {
            BuildingId = bsr.Building.Id,
            BuildingName = bsr.Building.Name,
            SiteId = bsr.Site.Id,
            SiteName = bsr.Site.Name,
            RegionId = bsr.Region.Id,
            RegionName = bsr.Region.Name
        })
        .FirstOrDefault() ?? throw new ResourceNotFoundException($"Location with Building ID {buildingId} not found.");

        return location;
    }

    public async Task<RegionResponse> GetRegionByIdAsync(int regionId, CancellationToken cancellationToken)
    {
        var region = _dbContext.Regions.FirstOrDefault(r => r.Id == regionId) ?? throw new ResourceNotFoundException($"Region with ID {regionId} not found.");
        var regionResponse = new RegionResponse
        {
            Id = region.Id,
            Name = region.Name
        };
        return regionResponse;
    }

    public async Task<SiteResponse> GetSiteByIdAsync(int siteId, CancellationToken cancellationToken)
    {
        var site = _dbContext.Sites.FirstOrDefault(s => s.Id == siteId) ?? throw new ResourceNotFoundException($"Site with ID {siteId} not found.");
        var siteResponse = new SiteResponse
        {
            Id = site.Id,
            Name = site.Name,
            RegionId = site.RegionId
        };
        return siteResponse;
    }


    public async Task<BuildingResponse> GetBuildingByIdAsync(int buildingId, CancellationToken cancellationToken)
    {
        var building = _dbContext.Buildings.FirstOrDefault(b => b.Id == buildingId) ?? throw new ResourceNotFoundException($"Building with ID {buildingId} not found.");
        var buildingResponse = new BuildingResponse
        {
            Id = building.Id,
            Name = building.Name,
            SiteId = building.SiteId
        };
        return buildingResponse;
    }
}