using System.ComponentModel.DataAnnotations;
using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Application.DTO;
public class UserRequest
{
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
    public UserRole Role { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
