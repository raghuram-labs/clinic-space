using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Domain.Entities;

public class ClinicalSpaceStatus
{
    [Key]
    public Guid Id { get; set; }

    public Guid ClinicalSpaceRequestId { get; set; }

    public Enums.SpaceStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey(nameof(ActionTakenByUser))]
    public Guid ActionTakenBy { get; set; }

    [MaxLength(500)]
    public string? StatusNote { get; set; }

    public ClinicalSpaceRequest ClinicalSpaceRequest { get; set; } = null!;

    public User ActionTakenByUser { get; set; } = null!;
}
