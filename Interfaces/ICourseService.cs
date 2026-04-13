using University.DTOs;
using University.Models;

namespace University.Interfaces
{
    public interface ICourseService
    {
        public Task<int?> CreateCourseAsync(CreateCourseDto dto, int headOfDepartmentId);
        public Task<bool?> UpdateCourseAsync(UpdateCourseDto dto);
        public Task<int?> CreateCourseMaterialAsync(CreateCourseMaterialDto dto, int doctorId);
        public Task<IEnumerable<CourseDto>?> SearchAvilableCoursesAsync(int StudentId);
        public Task<bool?> AdminStartNewSeason(int DepartmentId, int adminId);
        public Task<IEnumerable<Course>?> GetDoctorCoursesAsync(int doctorId);
        public Task<IEnumerable<CourseMaterialDto?>> DoctorCourseMaterialsAsync(int doctorId, int courseId);
        public Task<IEnumerable<CourseMaterialDto?>> AllDoctorCoursesMaterialsAsync(int doctorId);
        public Task<bool?> DeleteCourseMaterialAsync(int materialId);

        public Task<IEnumerable<CourseMaterialDto?>> StudentCourseMaterialsAsync(int studentId, int enrollmentId);
        public Task<IEnumerable<CourseDto>> GetStudentAvilabeCourseInCurrentSemester(int studentId);
        public Task<IEnumerable<CourseDto>> GetStudentAvilabeCourse(int studentId);
        public Task<CourseStudentDetailDto> GetCourseDetailsForStudentAsync(int courseId, int studentId);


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