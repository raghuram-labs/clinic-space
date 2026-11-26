namespace ClinicSpace.Application.DTO;

public class SpaceRequestListResponse
{
    public string RequestId { get; init; } = string.Empty;
    public string RequesterFirstName { get; init; } = string.Empty;
    public string RequesterLastName { get; init; } = string.Empty;
    public string RequesterEmail { get; init; } = string.Empty;
    public string Region { get; init; } = string.Empty;
    public string Site { get; init; } = string.Empty;
    public string Building { get; init; } = string.Empty;
    public int BuildingId { get; init; }
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset EndDate { get; init; }
    public string? Status { get; init; }
    // public string? StatusDescription { get; set; }
    public int BudgetId { get; init; }
    public string BudgetFirstName { get; init; } = string.Empty;
    public string BudgetLastName { get; init; } = string.Empty;
    public string BudgetEmail { get; init; } = string.Empty;
    public int CostCode { get; init; }
    public bool IsActive { get; init; }
    public bool IsSinkRequired { get; init; }
    public bool IsClinicalCouchRequired { get; init; }
    public string AdditionalInfo { get; init; } = string.Empty;
    public string? ActionTakenBy { get; init; }
    public string? StatusNotes { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}