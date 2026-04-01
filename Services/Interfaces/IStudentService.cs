using University.DTOs;

namespace University.Services.Interfaces
{
    public interface IStudentService
    {
        // CRUD Operations
        Task<StudentDto> CreateStudentAsync(CreateStudentDto dto);
        Task<StudentDto> GetStudentByIdAsync(int id);
        Task<StudentDetailDto> GetStudentDetailsAsync(int id);
        Task<StudentDto> UpdateStudentAsync(int studentId, UpdateStudentDto dto, int? requestingUserId = null, string? requestingRole = null);
        Task<bool> DeleteStudentAsync(int studentId, int adminId);
        Task<bool> HardDeleteStudentAsync(int studentId, int adminId);
        
        // Student Management
        Task<(IEnumerable<StudentDto> Items, int TotalCount, int TotalPages)> GetAllStudentsAsync(StudentQueryParameters parameters);
        Task<IEnumerable<StudentDto>> GetStudentsByDepartmentAsync(int departmentId);
        Task<IEnumerable<StudentDto>> GetStudentsByProgramAsync(int programId);
        Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm, int? departmentId = null);
        
        // Student Lookup
        Task<StudentDto> GetStudentByEmailAsync(string email);
        Task<StudentDto> GetStudentByStudentNumberAsync(string studentNumber);
        
        // Academic Operations
        Task<bool> UpdateStudentGPAAsync(int studentId);
        Task<StudentStatisticsDto> GetStudentStatisticsAsync(int studentId);
        
        // Password Management
        Task<bool> ChangePasswordAsync(int studentId, string currentPassword, string newPassword);
        Task<string> ResetPasswordAsync(int studentId, int adminId);
        
        // Bulk Operations
        // Task<BulkOperationResult> BulkCreateStudentsAsync(List<CreateStudentDto> students);
        // Task<BulkOperationResult> BulkUpdateStudentStatusAsync(List<int> studentIds, bool isActive, int adminId);
    }
}