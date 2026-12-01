using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Exceptions;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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
        var region = await _dbContext.Regions
            .AsNoTracking()
            .Include(r => r.Sites)
            .FirstOrDefaultAsync(r => r.Id == regionId, cancellationToken)
            ?? throw new ResourceNotFoundException($"Region with ID {regionId} not found.");

        return new RegionResponse
        {
            Id = region.Id,
            Name = region.Name,
            Sites = region.Sites
                .OrderBy(site => site.Id)
                .Select(site => new SiteListResponse(site.Id, site.Name))
                .ToList()
        };
    }

    public Task<List<RegionListResponse>> GetRegionsAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Regions
            .AsNoTracking()
            .OrderBy(region => region.Id)
            .Select(region => new RegionListResponse(region.Id, region.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<SiteResponse> GetSiteByIdAsync(int siteId, CancellationToken cancellationToken)
    {
        return await _dbContext.Sites
            .AsNoTracking()
            .Where(site => site.Id == siteId)
            .Select(site => new SiteResponse
            {
                Id = site.Id,
                Name = site.Name,
                RegionId = site.RegionId,
                Buildings = site.Buildings
                    .OrderBy(building => building.Id)
                    .Select(building => new BuildingListResponse(building.Id, building.Name))
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new ResourceNotFoundException($"Site with ID {siteId} not found.");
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