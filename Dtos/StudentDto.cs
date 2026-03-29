using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public class StudentDto : BaseUserDto
    {
        public string? StudentNumber { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? CurrentSemester { get; set; }
        public double CurrentGPA { get; set; }
        public double TotalCredits { get; set; }

    }

    public class CreateStudentDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? StudentNumber { get; set; }
        public int? DepartmentId { get; set; }
        public string? CurrentSemester { get; set; }
    }

    public class UpdateStudentDto
    {
        [Required]
        public required string FirstName { get; set; }
        [Required]
        public required string LastName { get; set; }
        [Required]
        public required string PhoneNumber { get; set; }
        [Required]
        public required int DepartmentId { get; set; }
        [Required]
        public required bool IsActive { get; set; }
        public string? CurrentSemester { get; set; }
    }

    public class StudentDetailDto : StudentDto
    {
        public List<EnrollmentDto>? Enrollments { get; set; }
        public List<ExamResultDto>? ExamResults { get; set; }
        public double AttendancePercentage { get; set; }
    }
}