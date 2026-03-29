using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class ExamResult
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public int StudentId { get; set; }

        public int MarksObtained { get; set; }

        public double Percentage { get; set; }

        public required string Grade { get; set; }

        public required string Remarks { get; set; }

        public bool IsPassed { get; set; }

        public DateTime GradedDate { get; set; }
        public int EnrollmentId { get; set; }

        // Navigation properties
        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }
        [ForeignKey("StudentId")]
        public virtual Student? Student { get; set; }
        [ForeignKey("EnrollmentId")]
        public virtual Enrollment? Enrollment { get; set; }
        public virtual IEnumerable<ExamAnswer>? Answers { get; set; }
    }
}