namespace University.DTOs
{
    // Grade DTO - Main Data Object
    public class StudentGradeDto
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int Semester { get; set; }  // Changed to int
        public string DoctorName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public string Grade { get; set; } = string.Empty;  // Letter grade (A, B+, etc.)
        public double Percentage { get; set; }  // 0-100 scale
        public double GradePoints { get; set; }  // Converted to 4.0 scale for GPA
    }

    // Semester Statistics DTO
    public class SemesterStatisticsDto
    {
        public double CumulativeGPA { get; set; }
        public double SemesterGPA { get; set; }
        public double GPAChange { get; set; }
        public int TotalCourses { get; set; }
        public int TotalCredits { get; set; }
        public double AverageScore { get; set; }  // Average percentage (0-100)
    }

    // Complete Response DTO
    public class StudentGradesResponseDto
    {
        public List<StudentGradeDto> Grades { get; set; } = new();
        public SemesterStatisticsDto Statistics { get; set; } = new();
        public List<int> AvailableSemesters { get; set; } = new();  // Changed to List<int>
    }
}