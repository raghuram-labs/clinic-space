using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Application.DTO;
public class LoginRequest
{
    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string EmailId { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}