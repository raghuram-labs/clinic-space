using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Application.DTO;

public sealed class CreateSpaceRequestRequest : IValidatableObject
{
    [Required]
    [StringLength(36)]
    public string RequestedBy { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int BuildingId { get; init; }

    public DateTimeOffset StartDate { get; init; }

    public DateTimeOffset EndDate { get; init; }

    [Range(1, int.MaxValue)]
    public int BudgetId { get; init; }

    public bool IsSinkRequired { get; init; }

    public bool IsClinicalCouchRequired { get; init; }

    [Required]
    [StringLength(30, MinimumLength = 5)]
    public string AdditionalInfo { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(RequestedBy))
        {
            yield return new ValidationResult(
                "A non-empty requester ID is required.",
                [nameof(RequestedBy)]);
        }

        if (BudgetId <= 0)
        {
            yield return new ValidationResult(
                "A non-empty budget ID is required.",
                [nameof(BudgetId)]);
        }

        if (StartDate == default)
        {
            yield return new ValidationResult(
                "A start date is required.",
                [nameof(StartDate)]);
        }

        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "The end date must be later than the start date.",
                [nameof(EndDate)]);
        }
    }
}
