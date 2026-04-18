using System.ComponentModel.DataAnnotations;
using University.Models;

namespace University.DTOs
{
    public class CourseDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? Credits { get; set; }
        public int? HoursPerWeek { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? PrerequisiteCourseName { get; set; }
        public int MaxStudents { get; set; }
        public int EnrolledStudents { get; set; }
        public int Semester { get; set; }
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
        public int? PrerequisiteCourseId { get; set; } = 0;
        public int MaxStudents { get; set; }
        public int Semester { get; set; }
        public int AcademicYear { get; set; }
    }

    public class UpdateCourseDto
    {
        public required int CourseId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? Credits { get; set; }
        public int? HoursPerWeek { get; set; }
        public int? DoctorId { get; set; }
        public int? PrerequisiteCourseId { get; set; }
        public int? MaxStudents { get; set; }
        public bool? IsActive { get; set; }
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
        public double? Grade { get; set; } = 0;
        public string? LetterGrade { get; set; }
        public int? AttendancePercentage { get; set; }
        public DateTime? CompletionDate { get; set; }
    }

    public class CreateEnrollmentDto
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }
    public class FinishSemester
    {
        public int Semester{get;set;}
        public int CourseId {get;set;}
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
        public List<int> StudentIds { get; set; } = [];
    }

    public class BulkEnrollmentResultDto
    {
        public int Total { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; set; } = [];
    }

    public class CourseStatisticsDto
    {
        public int TotalEnrolled { get; set; }
        public int Completed { get; set; }
        public int Dropped { get; set; }
        public double AverageGrade { get; set; }
        public double PassRate { get; set; }
        public Dictionary<string, int> GradeDistribution { get; set; } = [];
    }
    public class StudentCourseStatisticsDto
    {
        public int TotalEnrolledStudents { get; set; }
        public int AvailableSeats { get; set; }
        public double AverageGrade { get; set; }
        public double PassRate { get; set; }
        public Dictionary<string, int> GradeDistribution { get; set; } = [];
        public double AverageAttendance { get; set; }
        public int TotalMaterials { get; set; }
        public int TotalResources { get; set; }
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

    public class CourseStudentDetailDto
    {
        // Basic Course Information
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Credits { get; set; }
        public int HoursPerWeek { get; set; }

        // Instructor Information
        public InstructorInfoDto Instructor { get; set; } = new();

        // Department and Program
        public string DepartmentName { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;

        // Schedule Information
        public List<ScheduleDto> Schedule { get; set; } = [];

        // Student's Progress in this Course
        public StudentCourseProgressDto Progress { get; set; } = new();

        // Course Materials
        public List<CourseMaterialDto> Materials { get; set; } = [];

        // Assignments
        public List<AssignmentSummaryDto> Assignments { get; set; } = [];

        // Exams
        public List<ExamSummaryDto> Exams { get; set; } = [];

        // Statistics
        public StudentCourseStatisticsDto Statistics { get; set; } = new();

        // Enrollment Status
        public EnrollmentStatusDto EnrollmentStatus { get; set; } = new();

        // Prerequisites
        public PrerequisiteDto? Prerequisite { get; set; } = new();

        // Resources
        public List<ResourceDto> Resources { get; set; } = [];
    }

    public class InstructorInfoDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Office { get; set; } = string.Empty;
        public string OfficeHours { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
    }

    public class StudentCourseProgressDto
    {
        public string EnrollmentStatus { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
        public double CurrentGrade { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
        public int AttendancePercentage { get; set; }

        // Assignment Progress
        public int TotalAssignments { get; set; }
        public int SubmittedAssignments { get; set; }
        public int GradedAssignments { get; set; }
        public double AssignmentsAverage { get; set; }

        // Exam Progress
        public int TotalExams { get; set; }
        public int CompletedExams { get; set; }
        public int UpcomingExams { get; set; }
        public double ExamsAverage { get; set; }

        // Overall Progress
        public double OverallProgress { get; set; }
        public double PredictedFinalGrade { get; set; }

        // Time Tracking
        public DateTime? LastActivity { get; set; }
        public int TotalHoursSpent { get; set; }
    }

    public class AssignmentSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int TotalMarks { get; set; }
        public string AssignmentType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Not Submitted, Submitted, Graded, Late
        public double? ObtainedMarks { get; set; }
        public string? Feedback { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public bool IsLate { get; set; }
        public int DaysRemaining { get; set; }
    }

    public class ExamSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public string ExamType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double? ObtainedMarks { get; set; }
        public double? Percentage { get; set; }
        public string? Grade { get; set; }
        public bool IsCompleted { get; set; }
        public int DaysRemaining { get; set; }
    }

    public class EnrollmentStatusDto
    {
        public int Id { get; set; }
        public bool IsEnrolled { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsWaitlisted { get; set; }
        public int? WaitlistPosition { get; set; }
        public bool CanEnroll { get; set; }
        public string? EnrollmentMessage { get; set; }
        public string? PrerequisiteRequirement { get; set; }
    }

    public class PrerequisiteDto
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public double? CompletedGrade { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class ResourceDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Link, Book, Video, Document
        public string Url { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateEnrollmentGradeDto
    {
        [Required]
        public int StudentId {get;set;}
        [Required]
        public int CourseId {get;set;}
        public double Grade { get; set; }
        public string? LetterGrade { get; set; }
        public int AttendancePercentage { get; set; }
    }

}