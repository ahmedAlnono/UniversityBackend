using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace University.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Title { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        public required string Description { get; set; }

        public int Credits { get; set; }

        public int HoursPerWeek { get; set; }

        public int? DepartmentId { get; set; }

        public int? ProgramId { get; set; }

        public int? DoctorId { get; set; }

        public int? PrerequisiteCourseId { get; set; }

        public int MaxStudents { get; set; }

        public required int Semester { get; set; }

        public int AcademicYear { get; set; }
        public int EnrolledStudents { get; set; }
        public DateTime LastEnrollmentDate { get; set; }= DateTime.UtcNow.AddMonths(3);
        public DateTime CompletationDate {get;set;}= DateTime.UtcNow.AddMonths(6);
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Department? Department { get; set; }
        public virtual ProgramModel? Program { get; set; }
        public virtual Doctor? Doctor { get; set; }
        [JsonIgnore]
        public virtual Course? PrerequisiteCourse { get; set; }
        [JsonIgnore]
        public virtual ICollection<Course>? DependentCourses { get; set; }
        public virtual ICollection<Enrollment>? Enrollments { get; set; }
        public virtual ICollection<Assignment>? Assignments { get; set; }
        public virtual ICollection<Exam>? Exams { get; set; }
        public virtual ICollection<CourseMaterial>? CourseMaterials { get; set; }
        public virtual ICollection<Schedule>? Schedules { get; set; }
        public virtual ICollection<Attendance>? Attendances { get; set; }
    }
}