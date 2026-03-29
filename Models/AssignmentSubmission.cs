using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class AssignmentSubmission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AssignmentId { get; set; }

        [Required]
        public int StudentId { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;

        public required string SubmissionText { get; set; }

        public required string FileAttachments { get; set; } // URLs to submitted files

        public int? MarksObtained { get; set; }

        public required string Feedback { get; set; }

        public DateTime? GradedDate { get; set; }

        public required string Status { get; set; } // Submitted, Late, Graded, Returned

        public bool IsLate => SubmissionDate > Assignment?.DueDate;
        public int EnrollmentId { get; set; }
        // Navigation properties
        public virtual Assignment? Assignment { get; set; }
        public virtual Student? Student { get; set; }
        public virtual Enrollment? Enrollment { get; set; }
    }
}