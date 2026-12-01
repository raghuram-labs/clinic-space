namespace ClinicSpace.Application.DTO;

/// <summary>Represents a region and its associated sites.</summary>
public sealed record RegionResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public List<SiteListResponse> Sites { get; init; } = [];
}
