using University.DTOs;

namespace University.Services.Interfaces
{
    public interface IEnrollmentService
    {
        public Task<int> CreateEnrollment(CreateEnrollmentDto dto);
        public Task<bool> UpdateEnrollment(UpdateEnrollmentDto dto);
        public Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentIdAsync(int studentId);
        public Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseIdAsync(int courseId);
        public Task<double> GetStudentGPA(int studentId);
        public Task<bool> DropEnrollment(int enrollmentId, int userId, string userRole);
        public Task<BulkEnrollmentResultDto> BulkEnrollStudentsAsync(int courseId, List<int> studentIds);
        public Task<CourseStatisticsDto> GetCourseStatisticsAsync(int courseId);
        public Task<EnrollmentDto> GetEnrollmentDetailsAsync(int enrollmentId, int userId, string userRole);
        public Task<bool> UpdateGradeAsync(int enrollmentId, double grade, string? feedback);
    
    
    
    }
    
}