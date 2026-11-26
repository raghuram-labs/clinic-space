using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Application.DTO;
public class SpaceRequestActionResponse
{
    public string RequestId { get; set; } = string.Empty;
    public string ActionTakenBy { get; set; } = string.Empty;
    public string? StatusNotes { get; set; }
    public SpaceStatus Status { get; set; }
}