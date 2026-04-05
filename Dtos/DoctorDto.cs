namespace University.DTOs
{
    public class DoctorDto : BaseUserDto
    {
        public string? EmployeeNumber { get; set; }
        public DateTime? HireDate { get; set; }
        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Office { get; set; }
        public string? OfficeHours { get; set; }
        public bool IsHeadOfDepartment { get; set; }
    }

    public class CreateDoctorDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? EmployeeNumber { get; set; }
        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public int? DepartmentId { get; set; }
        public string? Office { get; set; }
        public string? OfficeHours { get; set; }
    }

    public class UpdateDoctorDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Qualification { get; set; }
        public string? Specialization { get; set; }
        public int? DepartmentId { get; set; }
        public string? Office { get; set; }
        public string? OfficeHours { get; set; }
    }

    public class DoctorDetailDto : DoctorDto
    {
        public List<CourseDto>? Courses { get; set; }
        public List<ExamDto>? Exams { get; set; }
    }

    public class DoctorDashBoardStatistics
    {
        public int TotalCourses { get; set; }
        public int TotalStudent { get; set; }
        public int UpcommingExams { get; set; }
        public string Department { get; set; } = "";
        public IEnumerable<CourseDto>? Courses {get;set;}
    }
}