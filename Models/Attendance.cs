using System;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public DateTime Date { get; set; }

        public required string Status { get; set; } // Present, Absent, Late, Excused

        public TimeSpan? CheckInTime { get; set; }

        public TimeSpan? CheckOutTime { get; set; }

        public required string Remarks { get; set; }

        // Navigation properties
        public virtual required Student Student { get; set; }
        public virtual required Course Course { get; set; }
    }
}