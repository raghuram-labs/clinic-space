using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicSpace.Domain.Entities;

public class ClinicalSpaceRequest
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey(nameof(Building))]
    public Guid BuildingId { get; set; }

    [ForeignKey(nameof(RequestedByUser))]
    public Guid RequestedBy { get; set; }

    public DateTime RequestedStartDate { get; set; }

    public DateTime RequestedEndDate { get; set; }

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

    //also add IsSinkRequired, IsClinicalCouchRequired, AdditionalInformation, IsActive, CreatedAt, UpdatedAt fields to ClinicalSpaceRequest entity
}
