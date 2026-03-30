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
    }
}