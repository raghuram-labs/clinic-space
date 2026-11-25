namespace ClinicSpace.Application.DTO;
public class LocationResponse
{
    public int RegionId { get; init; }
    
    public string RegionName { get; init; }
    public int SiteId { get; init; }
    public string SiteName { get; init; }
    public int BuildingId { get; init; }
    public string BuildingName { get; init; }
}