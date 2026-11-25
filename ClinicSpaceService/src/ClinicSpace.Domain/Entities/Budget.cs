using System;
using System.ComponentModel.DataAnnotations;
using ClinicSpace.Domain.Enums;

namespace ClinicSpace.Domain.Entities
{
    public class Budget
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(30)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MinLength(2)]
        [MaxLength(30)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        public string EmailId { get; set; } = string.Empty;

        [MinLength(4)]
        [MaxLength(6)]
        public int CostCode { get; set; }

        public UserStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}