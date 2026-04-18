using System;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        public required string Status { get; set; } = "Enrolled"; // Enrolled, Completed, Dropped, Faild

        public double? Grade { get; set; }

        public string? LetterGrade { get; set; } = string.Empty;

        public int AttendancePercentage { get; set; }

        public DateTime? CompletionDate { get; set; }
        public bool IsActive { get; set; }

        public int AcademicYear { get; set; }

        public int Semester { get; set; }
        // Navigation properties
        public virtual Student? Student { get; set; }
        public virtual Course? Course { get; set; }
        public virtual ICollection<AssignmentSubmission>? AssignmentSubmissions { get; set; }
        public virtual ICollection<ExamResult>? ExamResults { get; set; }
    }
}