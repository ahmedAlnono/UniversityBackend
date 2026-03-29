using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public required string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public required string LastName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required byte[] PasswordHash { get; set; }

        [Required]
        public required byte[] PasswordSalt { get; set; }

        public required string PhoneNumber { get; set; }

        // public DateTime DateOfBirth { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; } = false;

        // public required string ProfilePictureUrl { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        [Required]
        [StringLength(20)]
        public required string AdminNumber { get; set; }

        [Required]
        [StringLength(50)]
        public required string Position { get; set; }

        public DateTime JoinedDate { get; set; }

        public required string Responsibilities { get; set; }

        public int? DepartmentId { get; set; }

        // Navigation properties
        public virtual Department? Department { get; set; }
    }
}