using System;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class Exam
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

        public DateTime ExamDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int DurationInMinutes { get; set; }

        public required string Location { get; set; }

        public int TotalMarks { get; set; }

        public int PassingMarks { get; set; }

        public required string ExamType { get; set; } // Midterm, Final, Quiz, Practical

        public string Status { get; set; } = "Scheduled"; // Scheduled, Ongoing, Completed, Cancelled

        // Navigation properties
        public virtual Course? Course { get; set; }
        public virtual Doctor? Doctor { get; set; }
        public virtual ICollection<ExamResult>? ExamResults { get; set; }
        public virtual ICollection<ExamQuestion>? ExamQuestions { get; set; }
    }
}