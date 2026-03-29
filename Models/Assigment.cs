using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class Assignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Title { get; set; }

        public required string Description { get; set; }

        [Required]
        public int CourseId { get; set; }

        public int? DoctorId { get; set; }

        public DateTime DueDate { get; set; }

        public int TotalMarks { get; set; }

        public required string AssignmentType { get; set; } // Homework, Project, Lab, Quiz

        public required string FileAttachments { get; set; } // URLs to files

        public bool IsGroupAssignment { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }
        [ForeignKey("DoctorId")]
        public virtual Doctor? Doctor { get; set; }
        public virtual ICollection<AssignmentSubmission>? Submissions { get; set; }
    }
}