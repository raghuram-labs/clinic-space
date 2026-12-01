using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Controllers;
[ApiController]
// [Authorize]
[Route("api/v1/location")]
public class LocationController(ILocationService locationService) : ControllerBase
{
    [HttpPost("region")]
    [ProducesResponseType<LocationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LocationResponse>> CreateRegion(
        [FromBody] RegionRequest request,
        CancellationToken cancellationToken)
    {
        var response = await locationService.CreateRegionAsync(request, cancellationToken);
        return CreatedAtAction(nameof(CreateRegion), response);
    }

    [HttpPost("site")]
    [ProducesResponseType<LocationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LocationResponse>> CreateSite(
        [FromBody] SiteRequest request,
        CancellationToken cancellationToken)
    {
        var response = await locationService.CreateSiteAsync(request, cancellationToken);
        return CreatedAtAction(nameof(CreateSite), response);
    }

    [HttpPost("building")]
    [ProducesResponseType<LocationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LocationResponse>> CreateBuilding(
        [FromBody] BuildingRequest request,
        CancellationToken cancellationToken)
    {
        var response = await locationService.CreateBuildingAsync(request, cancellationToken);
        return CreatedAtAction(nameof(CreateBuilding), response);
    }

    [HttpGet("region/{regionId}")]
    [ProducesResponseType<RegionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RegionResponse>> GetRegionById(
        [FromRoute] int regionId,
        CancellationToken cancellationToken)
    {
        var response = await locationService.GetRegionByIdAsync(regionId, cancellationToken);
        return Ok(response);
    }

    [HttpGet("region")]
    [ProducesResponseType<List<RegionListResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegionListResponse>>> GetRegions(
        CancellationToken cancellationToken)
    {
        var response = await locationService.GetRegionsAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("site/{siteId}")]
    [ProducesResponseType<SiteResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SiteResponse>> GetSiteById(
        [FromRoute] int siteId,
        CancellationToken cancellationToken)
    {
        var response = await locationService.GetSiteByIdAsync(siteId, cancellationToken);
        return Ok(response);
    }

    [HttpGet("building/{buildingId}")]
    [ProducesResponseType<LocationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BuildingResponse>> GetBuildingById(
        [FromRoute] int buildingId,
        CancellationToken cancellationToken)
    {
        var response = await locationService.GetBuildingByIdAsync(buildingId, cancellationToken);
        return Ok(response);    
    }

    [HttpGet("location/{buildingId}")]
    [ProducesResponseType<LocationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LocationResponse>> GetLocationByBuildingId(
        [FromRoute] int buildingId,
        CancellationToken cancellationToken)
    {
        var response = await locationService.GetLocationByBuildingIdAsync(buildingId, cancellationToken);
        return Ok(response);    
    }
}