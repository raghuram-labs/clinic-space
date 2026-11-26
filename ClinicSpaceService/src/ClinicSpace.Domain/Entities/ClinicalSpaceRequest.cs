using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicSpace.Domain.Entities;

public class ClinicalSpaceRequest
{
    [Key]
    public string Id { get; set; } = null!;

    [ForeignKey(nameof(Building))]
    public int BuildingId { get; set; }

    [ForeignKey(nameof(RequestedByUser))]
    public string RequestedBy { get; set; } = string.Empty;

    public DateTime RequestedStartDate { get; set; }

    public DateTime RequestedEndDate { get; set; }

    [ForeignKey(nameof(Budget))]
    public int BudgetId { get; set; }

    public bool IsSinkRequired { get; set; }

    public bool IsClinicalCouchRequired { get; set; }

    [MinLength(5)]
    [MaxLength(30)]
    public string AdditionalInformation { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Building Building { get; set; } = null!;

    public User RequestedByUser { get; set; } = null!;

    public Budget Budget { get; set; } = null!;

}
