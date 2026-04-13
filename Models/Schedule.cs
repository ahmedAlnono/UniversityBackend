using System;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class Schedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? CourseCode { get; set; }

        public required string DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public required string RoomNumber { get; set; }

        public required string Building { get; set; }

        public required string ScheduleType { get; set; } // Lecture, Lab, Tutorial

        // Navigation properties
        public virtual Course? Course { get; set; }
    }
}