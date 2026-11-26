using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Domain.Entities;

public class ClinicalSpaceStatus
{
    [Key]
    public string Id { get; set; } = null!;

    [ForeignKey(nameof(ClinicalSpaceRequest))]
    public string ClinicalSpaceRequestId { get; set; } = string.Empty;

    public SpaceStatus Status { get; set; }

    [ForeignKey(nameof(ActionTakenByUser))]
    public string ActionTakenBy { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? StatusNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ClinicalSpaceRequest ClinicalSpaceRequest { get; set; } = null!;

    public User ActionTakenByUser { get; set; } = null!;
}
