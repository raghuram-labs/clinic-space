using ClinicSpace.Domain.Entities;

namespace ClinicSpace.Application.DTO;
public class UserResponse: User
{
 public string RoleDescription { get; set; }    
 public string StatusDescription { get; set; }
}