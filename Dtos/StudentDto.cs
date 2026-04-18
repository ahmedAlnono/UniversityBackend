using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    // Student DTOs
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public int CurrentSemester { get; set; }
        public double CurrentGPA { get; set; }
        public double TotalCredits { get; set; }
        public bool IsActive { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateStudentDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public int? DepartmentId { get; set; }
        public int ProgramId { get; set; }
        public int? CurrentSemester { get; set; }
    }

    public class UpdateStudentDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public int? DepartmentId { get; set; }
        public int? CurrentSemester { get; set; }
        public bool? IsActive { get; set; }
    }

    public class StudentDetailDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public int CurrentSemester { get; set; }
        public double CurrentGPA { get; set; }
        public double TotalCredits { get; set; }
        public double CreditsRequired { get; set; }
        public bool IsActive { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CourseSummaryDto>? CurrentCourses { get; set; }
        public List<CourseSummaryDto>? CompletedCourses { get; set; }
        public double AttendanceRate { get; set; }
        public string AcademicStanding { get; set; } = "";
        public double ProgressPercentage { get; set; }
    }

    public class StudentStatisticsDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public int TotalCoursesTaken { get; set; }
        public int CompletedCourses { get; set; }
        public int CurrentCourses { get; set; }
        public int FailedCourses { get; set; }
        public double GPA { get; set; }
        public double TotalCreditsEarned { get; set; }
        public double CreditsRequired { get; set; }
        public double ProgressPercentage { get; set; }
        public GradeDistributionDto? GradeDistribution { get; set; }
        public double AverageAttendance { get; set; }
        public string AcademicStanding { get; set; } = "";
        public List<SemesterBreakdownDto>? SemesterBreakdown { get; set; }
    }

    public class CourseSummaryDto
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = "";
        public string CourseTitle { get; set; } = "";
        public int Credits { get; set; }
        public string DoctorName { get; set; } = "";
        public string Status { get; set; } = "";
        public double Grade { get; set; }
        public string LetterGrade { get; set; } = "";
        public DateTime? CompletionDate { get; set; }
    }

    public class GradeDistributionDto
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }
        public int D { get; set; }
        public int F { get; set; }
    }

    public class SemesterBreakdownDto
    {
        public required int Semester { get; set; }
        public int CoursesCount { get; set; }
        public double AverageGrade { get; set; }
        public int CreditsEarned { get; set; }
    }

    public class StudentQueryParameters
    {
        public string? SearchTerm { get; set; }
        public int? DepartmentId { get; set; }
        public int? ProgramId { get; set; }
        public double? MinGPA { get; set; }
        public double? MaxGPA { get; set; }
        public bool? IsActive { get; set; }
        public string? Semester { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;

    }

    public class GetStudentDto
    {
        [EmailAddress]
        [MinLength(10)]
        public string? Email { get; set; }
        [Length(8, 8)]
        public string? StudentNumber { get; set; }
        public required string Password { get; set; }
    }

    public class UpcomingExamDto
    {
        public int ExamId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public string ExamType { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }

        // Course Information
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;

        // Doctor Information
        public int? DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;

        // Status
        public string Status { get; set; } = string.Empty;
        public bool IsPassed { get; set; }
        public bool IsCompleted { get; set; }

        // Days remaining
        public int DaysRemaining { get; set; }
        public string TimeUntilExam { get; set; } = string.Empty;

        // Student's preparation status (optional)
        public bool HasSubmitted { get; set; }
        public double? StudentScore { get; set; }
    }

    public class StudentsGradesDto
    {
        public string CourseTitle { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public int CourseSemester { get; set; }
        public EnrollmentDto? EnrollmentsStatus { get; set; }
        public IEnumerable<ExamResultDto> ExamResults { get; set; } = [];
        public string ProgramName { get; set; } = "";
    }
}