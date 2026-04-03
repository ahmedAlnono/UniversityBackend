using University.DTOs;

namespace University.Services.Interfaces
{
    public interface IStudentService
    {
        // CRUD Operations
        Task<StudentDto> CreateStudentAsync(CreateStudentDto dto, int doctorId);
        Task<(IEnumerable<StudentDto> Items, int TotalCount, int TotalPages)> GetAllStudentsAsync(StudentQueryParameters parameters);
        Task<StudentDto> GetStudentByIdAsync(int id);
        Task<StudentDto> GetStudentByEmailAsync(GetStudentDto dto);
        Task<StudentDto> GetStudentByStudentNumberAsync(GetStudentDto dto);
        Task<StudentDetailDto> GetStudentDetailsAsync(int id);
        Task<StudentDto> UpdateStudentAsync(int studentId, UpdateStudentDto dto, int? requestingUserId = null, string? requestingRole = null);
        Task<bool> DeleteStudentAsync(int studentId, int adminId);
        Task<bool> HardDeleteStudentAsync(int studentId, int adminId);
        public  Task<bool?> AdminActivateStudentAsync(int adminId,int studentId);
        public Task<bool?> DoctorActivateStudentAsync(int doctorId, int studentId);
        // Student Management
        Task<IEnumerable<StudentDto>> GetStudentsByDepartmentAsync(int departmentId);
        Task<IEnumerable<StudentDto>> GetStudentsByProgramAsync(int programId);
        Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm, int? departmentId = null);
        
        // Academic Operations
        Task<bool> UpdateStudentGPAAsync(int studentId);
        Task<StudentStatisticsDto> GetStudentStatisticsAsync(int studentId);
        
        // Password Management
        Task<bool> ChangePasswordAsync(int studentId, string currentPassword, string newPassword);
        Task<string> ResetPasswordAsync(int studentId, int adminId);
            Task<IEnumerable<UpcomingExamDto>> GetUpcomingExamsAsync(int studentId, int daysAhead = 30);
        
        // Bulk Operations
        // Task<BulkOperationResult> BulkCreateStudentsAsync(List<CreateStudentDto> students);
        // Task<BulkOperationResult> BulkUpdateStudentStatusAsync(List<int> studentIds, bool isActive, int adminId);
    }
}