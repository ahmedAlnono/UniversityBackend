using University.Models;

namespace University.DTOs
{
    public class CourseDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int Credits { get; set; }
        public int HoursPerWeek { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? PrerequisiteCourseName { get; set; }
        public int MaxStudents { get; set; }
        public int EnrolledStudents { get; set; }
        public string? Semester { get; set; }
        public int AcademicYear { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCourseDto
    {
        public required string Title { get; set; }
        public required string Code { get; set; }
        public required string Description { get; set; }
        public required int Credits { get; set; }
        public required int HoursPerWeek { get; set; }
        public required int DepartmentId { get; set; }
        public required int ProgramId { get; set; }
        public required int DoctorId { get; set; }
        public required int PrerequisiteCourseId { get; set; }
        public int MaxStudents { get; set; }
        public string Semester { get; set; } = string.Empty;
        public int AcademicYear { get; set; }
    }

    public class UpdateCourseDto
    {
        public required int CourseId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required int Credits { get; set; }
        public required int HoursPerWeek { get; set; }
        public required int DoctorId { get; set; }
        public required int PrerequisiteCourseId { get; set; }
        public required int MaxStudents { get; set; }
        public required bool IsActive { get; set; }
    }

    public class CourseDetailDto : CourseDto
    {
        public List<ScheduleDto>? Schedules { get; set; }
        public List<AssignmentDto>? Assignments { get; set; }
        public List<ExamDto>? Exams { get; set; }
        public List<CourseMaterialDto>? Materials { get; set; }
        public List<EnrollmentDto>? Enrollments { get; set; }
    }

    public class EnrollmentDto : BaseDto
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public string? CourseCode { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string? Status { get; set; }
        public double Grade { get; set; }
        public string? LetterGrade { get; set; }
        public int AttendancePercentage { get; set; }
        public DateTime? CompletionDate { get; set; }
    }

    public class CreateEnrollmentDto
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }

    public class UpdateEnrollmentDto
    {
        public required int EnrollmentId { get; set; }
        public required string Status { get; set; }
        public required double Grade { get; set; }
        public required string LetterGrade { get; set; }
        public DateTime? CompletionDate { get; set; }
    }
    // Add these to your DTOs file

    public class BulkEnrollmentDto
    {
        public int CourseId { get; set; }
        public List<int> StudentIds { get; set; } = new();
    }

    public class BulkEnrollmentResultDto
    {
        public int Total { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class CourseStatisticsDto
    {
        public int TotalEnrolled { get; set; }
        public int Completed { get; set; }
        public int Dropped { get; set; }
        public double AverageGrade { get; set; }
        public double PassRate { get; set; }
        public Dictionary<string, int> GradeDistribution { get; set; } = new();
    }

    public class UpdateGradeDto
    {
        public double Grade { get; set; }
        public string? Feedback { get; set; }
    }

    public class CourseEndDate
    {
        public DateTime LastEnrollmentDate { get; set; } = DateTime.UtcNow.AddMonths(6);

    }

}