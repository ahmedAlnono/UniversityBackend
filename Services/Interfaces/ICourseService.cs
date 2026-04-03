using University.DTOs;

namespace University.Services.Interfaces
{
    public interface ICourseService
    {
        public Task<int?> CreateCourseAsync(CreateCourseDto dto, int headOfDepartmentId);
        public Task<bool?> UpdateCourseAsync(UpdateCourseDto dto);
        public Task<int?> CreateCourseMaterialAsync(CreateCourseMaterialDto dto, int doctorId);
        public Task<IEnumerable<CourseDto>?> SearchAvilableCoursesAsync(int StudentId);
        public Task<bool?> AdminStartNewSeason(int DepartmentId, int adminId);
        // Task<CourseDto> GetCourseByIdAsync(int courseId);

        // // Search courses
        // Task<IEnumerable<CourseDto>> SearchCoursesAsync(string searchTerm, int? departmentId = null);

        // // Delete course
        // Task<bool> DeleteCourseAsync(int courseId);

        // // Get course materials
        // Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsAsync(int courseId);

        // // Get course by code
        // Task<CourseDto> GetCourseByCodeAsync(string courseCode);

        // // Get courses by department
        // Task<IEnumerable<CourseDto>> GetCoursesByDepartmentAsync(int departmentId);

        // // Get courses by program
        // Task<IEnumerable<CourseDto>> GetCoursesByProgramAsync(int programId);


    }
}