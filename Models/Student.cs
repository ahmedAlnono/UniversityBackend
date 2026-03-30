using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class Student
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
        public string? StudentNumber { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public int? DepartmentId { get; set; }

        [StringLength(10)]
        public string? CurrentSemester { get; set; }

        public double CurrentGPA { get; set; }
        public int ProgramId { get; set; }
        public double CreditRequired {get;set;} = 0.0;
        public double TotalCredits {get;set;} = 0.0;

        // Navigation properties
        [ForeignKey("ProgramId")]
        public virtual ProgramModel? Program { get; set; }
        [ForeignKey("DepartmentId")]
        public virtual Department? Department { get; set; }
        public virtual ICollection<Enrollment>? Enrollments { get; set; }
        public virtual ICollection<AssignmentSubmission>? AssignmentSubmissions { get; set; }
        public virtual ICollection<ExamResult>? ExamResults { get; set; }
        public virtual ICollection<Attendance>? Attendances { get; set; }
    }
}