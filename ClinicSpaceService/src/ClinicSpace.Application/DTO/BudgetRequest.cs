using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Application.DTO;
public class BudgetRequest{
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string EmailId { get; set; } = string.Empty;

    [Required]
    public int CostCode { get; set; }
}