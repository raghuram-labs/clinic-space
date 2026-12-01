namespace ClinicSpace.Application.DTO;

/// <summary>Represents a site and its associated buildings.</summary>
public sealed record SiteResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int RegionId { get; init; }
    public List<BuildingListResponse> Buildings { get; init; } = [];
}
