using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public class ScheduleDto : BaseDto
    {
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? CourseCode { get; set; }
        public string? DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? RoomNumber { get; set; }
        public string? Building { get; set; }
        public string? ScheduleType { get; set; }
    }

    public class CreateScheduleDto
    {
        [Required]
        public int CourseId { get; set; }
        [Required]
        public required string DayOfWeek { get; set; }
        [Required]
        public TimeSpan StartTime { get; set; }
        [Required]
        public TimeSpan EndTime { get; set; }
        [Required]
        public required string RoomNumber { get; set; }
        [Required]
        public required string Building { get; set; }
        [Required]
        public string? ScheduleType { get; set; } = "Lecture";
    }
    public class UpdateScheduleDto
    {
        [Required]

        public required int Id { get; set; }
        [Required]
        public required string DayOfWeek { get; set; }
        [Required]
        public required TimeSpan StartTime { get; set; }
        [Required]
        public required TimeSpan EndTime { get; set; }
        [Required]
        public required string RoomNumber { get; set; }
        [Required]
        public required string Building { get; set; }
        public string? ScheduleType { get; set; } = "Lecture";
    }

    public class AttendanceDto : BaseDto
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public DateTime Date { get; set; }
        public string? Status { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string? Remarks { get; set; }
    }

    public class MarkAttendanceDto
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public string? Status { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string? Remarks { get; set; }
    }

    public class BulkAttendanceDto
    {
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public List<StudentAttendanceDto>? Attendances { get; set; }
    }

    public class StudentAttendanceDto
    {
        public int StudentId { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
    }
}