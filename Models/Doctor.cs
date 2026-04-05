using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace University.Models
{
    public class Doctor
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
        [StringLength(20)]
        public string? EmployeeNumber { get; set; }

        public DateTime HireDate { get; set; }

        [StringLength(100)]
        public required string Qualification { get; set; }

        [StringLength(100)]
        public required string Specialization { get; set; }

        public int? DepartmentId { get; set; }

        public string? Office { get; set; }

        public string? OfficeHours { get; set; }

        public bool IsHeadOfDepartment { get; set; } = false;

        // Navigation properties
        [JsonIgnore]
        public virtual Department? Department { get; set; }
        [JsonIgnore]
        public virtual ICollection<Course>? Courses { get; set; }
        [JsonIgnore]
        public virtual ICollection<Exam>? Exams { get; set; }
        [JsonIgnore]
        public virtual ICollection<Assignment>? Assignments { get; set; }
    }
}