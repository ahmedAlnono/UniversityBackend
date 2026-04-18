using University.DTOs;
namespace University.Interfaces
{
    public interface IGradeService
    {
        public Task<StudentGradesResponseDto> GetStudentGradesAsync(int studentId, int? semester = null);
        public Task<List<int>> GetAvailableSemestersAsync(int studentId);
        public Task<SemesterStatisticsDto> GetStudentStatisticsAsync(int studentId, int? semester = null);
    }

}