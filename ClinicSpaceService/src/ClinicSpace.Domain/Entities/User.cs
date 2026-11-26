/*
add following fields to User 
id - guid, Primary Key
firstname - string minlength 2, max length 30
lastname - string minlength 2, max length 30
emailid - string minlength 5, max length 100
role - from userRole enum
status - from UserStatus enum
password - string minlength 8, max length 100, should be hashed and salted
createdAt
updatedAt
*/

using System.ComponentModel.DataAnnotations;
using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Domain.Entities;

public class User
{
	[Key]
	public string Id { get; set; } = null!;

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
	public UserStatus Status { get; set; }

	// Store only the salted password hash here, never the plaintext password.
	[Required]
	[StringLength(100, MinimumLength = 8)]
	public string Password { get; set; } = string.Empty;

	public DateTime CreatedAt { get; set; }

	public DateTime UpdatedAt { get; set; }
}