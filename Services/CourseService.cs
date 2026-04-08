using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class CourseService(
        AppDbContext context,
        ILogger<CourseService> logger,
        IMemoryCache memoryCache
    ) : ICourseService
    {
        private const string COURSE_CACHE_KEY = "course_";
        private const string DOCTOR_COURSES_CACHE_KEY_PREFIX = "docto_courses_";
        private const string STUDENT_COURSES_CACHE_KEY_PREFIX = "student_courses_";
        private const int CACHE_DURATION_MINUTES = 30;
        public async Task<int?> CreateCourseAsync(CreateCourseDto dto, int headOfDepartmentId)
        {
            try
            {
                if (await context.Courses.AnyAsync(c => c.Code == dto.Code || c.Title == dto.Title))
                {
                    throw new Exception("Course code allready exist");
                }

                var department = await context.Departments
                .Include(d => d.Programs)
                .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId)
                ?? throw new Exception("department not found");

                if (department.HeadOfDepartmentId != headOfDepartmentId)
                {
                    throw new Exception("the doctor cann't create course for athor department");
                }
                var program = (department?.Programs?.FirstOrDefault(p => p.Id == dto.ProgramId))
                ?? throw new Exception("The program not in department");

                var course = new Course
                {
                    Title = dto.Title,
                    Code = dto.Code,
                    Description = dto.Description,
                    Credits = dto.Credits,
                    HoursPerWeek = dto.HoursPerWeek,
                    DepartmentId = dto.DepartmentId,
                    ProgramId = dto.ProgramId,
                    DoctorId = dto.DoctorId,
                    PrerequisiteCourseId = dto.PrerequisiteCourseId,
                    MaxStudents = dto.MaxStudents,
                    Semester = dto.Semester,
                    AcademicYear = dto.AcademicYear,
                };
                context.Courses.Add(course);
                await context.SaveChangesAsync();
                return course.Id;
            }
            catch (Exception)
            {
                logger.LogWarning("Fail to create new course");
                throw;
            }
        }

        public async Task<bool?> UpdateCourseAsync(UpdateCourseDto dto)
        {
            try
            {
                var course = await context
                .Courses
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId)
                ?? throw new Exception("Course not found");
                if(dto.Title is not null)
                course.Title = dto.Title;
                if(dto.Description is not null)
                course.Description = dto.Description;
                if(dto.Credits.HasValue)
                course.Credits = (int)dto.Credits;
                if(dto.HoursPerWeek.HasValue)
                course.HoursPerWeek = (int)dto.HoursPerWeek;
                if(dto.DoctorId.HasValue)
                course.DoctorId = dto.DoctorId;
                if(dto.PrerequisiteCourseId.HasValue)
                course.PrerequisiteCourseId = dto.PrerequisiteCourseId;
                if(dto.MaxStudents.HasValue)
                course.MaxStudents = (int)dto.MaxStudents;
                if(dto.IsActive.HasValue)
                course.IsActive = (bool)dto.IsActive;

                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to create new course");
                throw;
            }
        }

        public async Task<int?> CreateCourseMaterialAsync(CreateCourseMaterialDto dto, int doctorId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                if (!await context.Courses.AnyAsync(
                    c => c.Id == dto.CourseId &&
                    c.DoctorId == doctorId
                ))
                {
                    throw new Exception("Course not found or doctor not allowed to create material");
                }
                var material = new CourseMaterial
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    CourseId = dto.CourseId,
                    MaterialType = dto.MaterialType,
                    FileUrl = dto.FileUrl,
                    DoctorId = doctorId,
                    StartDate = dto.StartDate
                };

                context.CourseMaterials.Add(material);
                await context.SaveChangesAsync();
                return material.Id;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex, "fail to create course material with doctorId {id}", doctorId);
                throw;
            }
        }
        public async Task<bool?> DeleteCourseMaterialAsync(int materialId)
        {
            try
            {
                var material =  await context.CourseMaterials
                .FirstOrDefaultAsync(m=>m.Id == materialId)
                ?? throw new Exception("Material not found");
                context.CourseMaterials.Remove(material);
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to delete material {materialId}",materialId);
                throw;
            }
        }

        public async Task<IEnumerable<CourseDto>?> SearchAvilableCoursesAsync(int StudentId)
        {
            try
            {
                var student = await context
                .Students
                .FirstOrDefaultAsync(s => s.Id == StudentId)
                ?? throw new Exception("student not found");

                var courses = await context
                .Courses
                .Include(c => c.Department)
                .Include(c => c.Program)
                .Include(c => c.Doctor)
                .Where(c => c.ProgramId == student.ProgramId
                && c.Department != null && c.Program != null && c.Doctor != null
                && c.IsActive)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    HoursPerWeek = c.HoursPerWeek,
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department!.Name,
                    ProgramId = c.ProgramId,
                    ProgramName = c.Program!.Name,
                    DoctorId = c.DoctorId,
                    DoctorName = c.Doctor!.FullName,
                    PrerequisiteCourseName = c.PrerequisiteCourse!.Title,
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    IsActive = c.IsActive
                }).ToListAsync();

                return courses;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get studnet courses");
                throw;
            }
        }

        public async Task<bool?> AdminStartNewSeason(int DepartmentId, int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                var courses = await context.Courses
                .AsNoTracking()
                .Where(c => c.DepartmentId == DepartmentId)
                .Select(c => new CourseEndDate
                {
                    LastEnrollmentDate = c.LastEnrollmentDate
                }).ToArrayAsync();
                for (int i = 0; i < courses.Length; i++)
                {
                    courses[i].LastEnrollmentDate = DateTime.UtcNow.AddMonths(6);
                }
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception ex)
            {
                logger.LogWarning(ex, "fail to start new year");
                throw;
            }
        }
        public async Task<IEnumerable<Course>?> GetAllCoursesAsync(int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                return await context.Courses.ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<Course>?> GetDoctorCoursesAsync(int doctorId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == doctorId))
                {
                    throw new Exception("you are not doctor");
                }
                var courses = await context.Courses
                .Where(c => c.DoctorId == doctorId)
                .ToListAsync();
                memoryCache.Set(DOCTOR_COURSES_CACHE_KEY_PREFIX + doctorId, courses);
                return courses;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseMaterialDto?>> StudentCourseMaterialsAsync(int studentId, int enrollmentId)
        {
            try
            {
                var student = await context.Students
                .FirstOrDefaultAsync(s => s.Id == studentId)
                ?? throw new Exception("student not found");
                if (student.CreditRequired > 10)
                {
                    throw new Exception("you must pay your cridits");
                }
                var enrollment = await context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId)
                ?? throw new Exception("enrollment not found");
                if (!enrollment.IsActive)
                {
                    throw new Exception("enrollment not active");
                }

                return await context.CourseMaterials
                .Where(c => c.CourseId == enrollment.CourseId)
                .OrderBy(c => c.UploadedAt)
                .Select(c => new CourseMaterialDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CourseId = c.CourseId,
                    DoctorId = c.DoctorId,
                    MaterialType = c.MaterialType,
                    FileUrl = c.FileUrl,
                    UploadedAt = c.UploadedAt,
                    Downloads = c.Downloads
                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseMaterialDto?>> DoctorCourseMaterialsAsync(int doctorId, int courseId)
        {
            try
            {
                var doctor = await context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctorId)
                ?? throw new Exception("doctor not found");

                if (!await context.Courses
                .AnyAsync(e => e.Id == courseId))
                {
                    return [];
                }

                return await context.CourseMaterials
                .Where(c => c.CourseId == courseId)
                .OrderBy(c => c.UploadedAt)
                .Select(c => new CourseMaterialDto
                {
                    Title = c.Title,
                    Description = c.Description,
                    CourseId = c.CourseId,
                    DoctorId = c.DoctorId,
                    MaterialType = c.MaterialType,
                    FileUrl = c.FileUrl,
                    UploadedAt = c.UploadedAt,
                    Downloads = c.Downloads
                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CourseMaterialDto?>> AllDoctorCoursesMaterialsAsync(int doctorId)
        {
            try
            {
                var doctor = await context.Doctors
                .FirstOrDefaultAsync(d=>d.Id == doctorId)
                ?? throw new Exception("doctor not found");

                var materials = await context.CourseMaterials
                .Where(m => m.DoctorId == doctor.Id)
                .OrderBy(m=> m.StartDate)
                .Select(c=>new CourseMaterialDto
                {
                    Id= c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CourseId = c.CourseId,
                    DoctorId = c.DoctorId,
                    MaterialType = c.MaterialType,
                    FileUrl = c.FileUrl,
                    UploadedAt = c.UploadedAt,
                    Downloads = c.Downloads
                }).ToListAsync();
                return materials;
            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
        public async Task<IEnumerable<CourseDto>> GetStudentAvilabeCourse(int studentId)
        {
            try
            {
                var student = await context.Students
                .FirstOrDefaultAsync()
                ?? throw new Exception("student not found");
                return await context.Courses
                .Include(c => c.Doctor)
                .Include(c=>c.Department)
                .OrderBy(c => c.Semester)
                .Where(c => c.ProgramId == student.ProgramId && c.IsActive)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    HoursPerWeek = c.HoursPerWeek,
                    DoctorName = c.Doctor!= null? c.Doctor.FullName : "Unknown",
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    DepartmentName = c.Department!.Name ?? "Unknown",
                    IsActive = c.IsActive

                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    
        public async Task<IEnumerable<CourseDto>> GetStudentAvilabeCourseInCurrentSemester(int studentId)
        {
            try
            {
                var student = await context.Students
                .FirstOrDefaultAsync()
                ?? throw new Exception("student not found");
                return await context.Courses
                .Include(c => c.Doctor)
                .OrderBy(c => c.Semester)
                .Where(c => c.ProgramId == student.ProgramId && c.IsActive && c.Semester == student.CurrentSemester)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Description = c.Description,
                    Credits = c.Credits,
                    HoursPerWeek = c.HoursPerWeek,
                    DoctorName = c.Doctor!= null? c.Doctor.FullName : "Unknown",
                    MaxStudents = c.MaxStudents,
                    EnrolledStudents = c.EnrolledStudents,
                    Semester = c.Semester,
                    AcademicYear = c.AcademicYear,
                    IsActive = c.IsActive
                }).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    }
}