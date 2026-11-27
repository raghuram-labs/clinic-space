using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Application.DTO;
public class SpaceRequestActionResponse
{
    public string RequestId { get; set; } = string.Empty;
    public string ClinicalSpaceStatusId { get; set; } = string.Empty;
    public string ClinicalSpaceRequestId { get; set; } = string.Empty;
    public string ActionTakenBy { get; set; } = string.Empty;
    public string ActionTakenByFirstName { get; set; } = string.Empty;
    public string ActionTakenByLastName { get; set; } = string.Empty;
    public string ActionTakenByEmail { get; set; } = string.Empty;
    public string? StatusNotes { get; set; }
    public SpaceStatus Status { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public string RequestedByFirstName { get; set; } = string.Empty;
    public string RequestedByLastName { get; set; } = string.Empty;
    public string RequestedByEmail { get; set; } = string.Empty;
}